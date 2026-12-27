#include "wm.h"
#include <glib-unix.h>
#include <stdlib.h>
#include <signal.h>
#include <string.h>

/* The displayed rows borrow their targets from items. Never rebuild that
 * array while an active session is using one of them. */
static GtkWidget *picker, *stop, *entry, *rows, *status, *mode, *go;
static GtkWidget *button_text, *search_hint, *stop_title;
static GtkWidget *badge, *picture, *placeholder, *caption, *resolution;
static GPtrArray *items;
static guint last_number;
static Pin session;
static gboolean updating, xwayland, show_auxiliary;
static GtkWidget *extras_label;
static Window self;
static Atom open_request;
static GtkStatusIcon *tray_icon;
static GtkWidget *tray_menu;
static GdkPixbuf *tray_idle_art, *tray_active_art;
static Atom tray_selection;
static Window tray_owner;
static gboolean parked;
static void update_tray_icon(void);

static GtkWidget *style(GtkWidget *w, const char *name) {
    gtk_style_context_add_class(gtk_widget_get_style_context(w), name);
    return w;
}
static GtkWidget *box(GtkOrientation orient, int spacing) { return gtk_box_new(orient, spacing); }
static GtkWidget *label(const char *s, const char *css) {
    GtkWidget *w = style(gtk_label_new(s), css);
    gtk_label_set_xalign(GTK_LABEL(w), 0);
    gtk_label_set_single_line_mode(GTK_LABEL(w), TRUE);
    return w;
}
static GtkWidget *clipped(const char *s, const char *css) {
    GtkWidget *w = label(s, css);
    gtk_label_set_ellipsize(GTK_LABEL(w), PANGO_ELLIPSIZE_END);
    gtk_label_set_max_width_chars(GTK_LABEL(w), 1);
    return w;
}
static void add(GtkWidget *parent, GtkWidget *child, gboolean grow) {
    gtk_box_pack_start(GTK_BOX(parent), child, grow, TRUE, 0);
}
/* Draw marks as paths: minimal Linux installations often have no ✓/↵ glyphs. */
enum { CHECK, ENTER, REFRESH, EYE };
static gboolean draw_symbol(GtkWidget *w, cairo_t *cr, gpointer data) {
    int kind = GPOINTER_TO_INT(data);
    cairo_translate(cr, (gtk_widget_get_allocated_width(w)-18)/2., (gtk_widget_get_allocated_height(w)-18)/2.);
    cairo_set_line_cap(cr, CAIRO_LINE_CAP_ROUND);
    cairo_set_line_join(cr, CAIRO_LINE_JOIN_ROUND);
    cairo_set_line_width(cr, 1.9);
    if (kind == CHECK) {
        GtkWidget *r = gtk_widget_get_ancestor(w, GTK_TYPE_LIST_BOX_ROW);
        if (!r || !gtk_list_box_row_is_selected(GTK_LIST_BOX_ROW(r))) return FALSE;
        cairo_set_source_rgb(cr, 0.16, 0.35, 0.87);
        cairo_move_to(cr, 3, 9); cairo_line_to(cr, 7, 13); cairo_line_to(cr, 15, 5);
    } else if (kind == ENTER) {
        cairo_set_source_rgb(cr, 1, 1, 1);
        cairo_move_to(cr,15,4); cairo_line_to(cr,15,11); cairo_line_to(cr,3,11);
        cairo_line_to(cr,7,7); cairo_move_to(cr,3,11); cairo_line_to(cr,7,15);
    } else if (kind == EYE) {
        if (show_auxiliary) cairo_set_source_rgb(cr, 0.16, 0.35, 0.87);
        else cairo_set_source_rgb(cr, 0.09, 0.13, 0.23);
        cairo_move_to(cr, 1,9);
        cairo_curve_to(cr, 5,1, 13,1, 17,9);
        cairo_curve_to(cr, 13,17, 5,17, 1,9);
        cairo_new_sub_path(cr); cairo_arc(cr,9,9,2.4,0,2*G_PI);
        if (show_auxiliary) { cairo_move_to(cr, 3,2); cairo_line_to(cr,15,16); }
    } else {
        cairo_set_source_rgb(cr, 0.09, 0.13, 0.23);
        cairo_arc(cr, 9, 9, 6, .4, 5.5);
        cairo_move_to(cr,14,1.5); cairo_line_to(cr,14,6); cairo_line_to(cr,9.5,6);
    }
    cairo_stroke(cr);
    return FALSE;
}
static GtkWidget *symbol(int kind) {
    GtkWidget *w = gtk_drawing_area_new();
    gtk_widget_set_size_request(w, 18, 18);
    g_signal_connect(w, "draw", G_CALLBACK(draw_symbol), GINT_TO_POINTER(kind));
    return w;
}
static GtkWidget *action(const char *text, int kind) {
    GtkWidget *btn = kind == EYE ? gtk_toggle_button_new() : gtk_button_new();
    GtkWidget *line = box(GTK_ORIENTATION_HORIZONTAL, 8);
    gtk_widget_set_halign(line, GTK_ALIGN_CENTER);
    GtkWidget *title = label(text, "button-text");
    if (kind == ENTER) button_text = title;
    if (kind == EYE) extras_label = title;
    if (kind != ENTER) add(line, symbol(kind), FALSE);
    add(line, title, FALSE);
    if (kind == ENTER) add(line, symbol(kind), FALSE);
    gtk_container_add(GTK_CONTAINER(btn), line);
    return btn;
}
static void show_text(GtkWidget *w, const char *s) { gtk_label_set_text(GTK_LABEL(w), s); }
static void message(const char *s, gboolean error) {
    GtkStyleContext *ctx = gtk_widget_get_style_context(status);
    if (error) gtk_style_context_add_class(ctx, "error");
    else gtk_style_context_remove_class(ctx, "error");
    show_text(status, s);
}
static Target *selected(void) {
    GtkListBoxRow *r = gtk_list_box_get_selected_row(GTK_LIST_BOX(rows));
    return r ? g_object_get_data(G_OBJECT(r), "item") : NULL;
}
static void preview(void) {
    Target *t = selected();
    gtk_widget_set_sensitive(go, !!t);
    GdkRectangle monitor = {0};
    GdkPixbuf *img = t ? wm_preview(t, 274, 150, &monitor) : NULL;
    g_autofree char *id = t ? g_strdup_printf("已选 %02u", t->number) : g_strdup("未选择");
    g_autofree char *size = monitor.width ? g_strdup_printf("所在显示器   ·   %d × %d", monitor.width, monitor.height) : g_strdup("");
    show_text(badge, id);
    show_text(caption, t ? t->title : "");
    show_text(resolution, size);
    gtk_image_set_from_pixbuf(GTK_IMAGE(picture), img);
    gtk_widget_set_visible(picture, !!img);
    gtk_widget_set_visible(placeholder, !img);
    show_text(placeholder, !t ? "请选择一个窗口" : t->minimized ? "窗口已最小化" : "此窗口暂时无法预览");
    if (img) g_object_unref(img);
}
static void on_select(GtkListBox *list, GtkListBoxRow *row, gpointer data) {
    if (!updating) preview();
}
static void row_for(Target *t) {
    GtkWidget *row = gtk_list_box_row_new();
    GtkWidget *line = box(GTK_ORIENTATION_HORIZONTAL, 14);
    GtkWidget *info = box(GTK_ORIENTATION_VERTICAL, 3);
    g_autofree char *number = g_strdup_printf("%02u", t->number);
    g_autofree char *desc = g_strconcat(t->app, t->auxiliary ? "   ·   隐藏窗口" : "", t->minimized ? "   ·   已最小化" : "", NULL);
    GtkWidget *no = label(number, "num");
    gtk_label_set_xalign(GTK_LABEL(no), 0.5);
    gtk_widget_set_valign(no, GTK_ALIGN_CENTER);
    gtk_widget_set_valign(info, GTK_ALIGN_CENTER);
    gtk_widget_set_size_request(line, -1, 54);
    add(line, no, FALSE);
    add(info, clipped(t->title, "title"), FALSE);
    add(info, clipped(desc, "muted"), FALSE);
    add(line, info, TRUE);
    add(line, symbol(CHECK), FALSE);
    gtk_container_add(GTK_CONTAINER(row), line);
    g_object_set_data(G_OBJECT(row), "item", t);
    gtk_list_box_insert(GTK_LIST_BOX(rows), row, -1);
}
static void clear_rows(void) {
    GList *all = gtk_container_get_children(GTK_CONTAINER(rows));
    for (GList *it = all; it; it = it->next) gtk_widget_destroy(it->data);
    g_list_free(all);
}
static void render_list(Window preferred, gboolean keep_scroll) {
    if (updating || session.target) return;
    updating = TRUE;
    GtkAdjustment *scroll = gtk_list_box_get_adjustment(GTK_LIST_BOX(rows));
    double offset = scroll ? gtk_adjustment_get_value(scroll) : 0;
    clear_rows();
    g_autofree char *q = g_utf8_casefold(gtk_entry_get_text(GTK_ENTRY(entry)), -1);
    gtk_widget_set_visible(search_hint, !*q);
    g_strstrip(q);
    gboolean numeric = *q && strspn(q, "0123456789") == strlen(q);
    guint64 n = numeric ? g_ascii_strtoull(q, NULL, 10) : 0;
    guint matched = 0, suppressed = 0, index = 0;
    for (guint i = 0; i < items->len; ++i) {
        Target *t = g_ptr_array_index(items, i);
        if (!show_auxiliary && t->auxiliary) { ++suppressed; continue; }
        if (numeric) { if (n != t->number) continue; }
        else if (*q) {
            g_autofree char *a = g_utf8_casefold(t->title, -1);
            g_autofree char *b = g_utf8_casefold(t->app, -1);
            if (!strstr(a,q) && !strstr(b,q)) continue;
        }
        if (preferred == t->id) index = matched;
        row_for(t); ++matched;
    }
    gtk_widget_show_all(rows);
    if (matched) gtk_list_box_select_row(GTK_LIST_BOX(rows), gtk_list_box_get_row_at_index(GTK_LIST_BOX(rows),index));
    if (scroll) gtk_adjustment_set_value(scroll, keep_scroll ? offset : index > 5 ? (index - 5) * 60 : 0);
    updating = FALSE;
    g_autofree char *note = suppressed ? g_strdup_printf("    ·    已隐藏 %u 个", suppressed) : g_strdup("");
    g_autofree char *s = g_strdup_printf("%s %u 个窗口%s    ·    F5 刷新列表", *q ? "匹配" : "共", matched, note);
    message(s, FALSE); preview();
}
static void filter(void) { render_list(None, FALSE); }
static void toggle_extras(GtkToggleButton *button, gpointer unused) {
    Target *t = selected();
    show_auxiliary = gtk_toggle_button_get_active(button);
    show_text(extras_label, show_auxiliary ? "收起隐藏窗口" : "显示隐藏窗口");
    render_list(t ? t->id : None, FALSE);
    gtk_widget_grab_focus(entry);
}
static void reload_list(Window preferred) {
    if (session.target) return;
    updating = TRUE;
    clear_rows();
    if (items) g_ptr_array_free(items, TRUE);
    Window controls = stop && gtk_widget_get_realized(stop) ? GDK_WINDOW_XID(gtk_widget_get_window(stop)) : None;
    items = wm_list(self, controls);
    last_number = items->len;
    gtk_entry_set_text(GTK_ENTRY(entry), "");
    updating = FALSE;
    gtk_widget_grab_focus(entry);
    render_list(preferred, FALSE);
}
static void refresh(void) { reload_list(None); }
static gint by_number(gconstpointer a, gconstpointer b) {
    guint x = (*(Target * const *)a)->number, y = (*(Target * const *)b)->number;
    return (x > y) - (x < y);
}
static gboolean same_row(const Target *a, const Target *b) {
    return a->id == b->id && a->pid == b->pid && a->minimized == b->minimized &&
           a->auxiliary == b->auxiliary && !strcmp(a->title, b->title) && !strcmp(a->app, b->app);
}
static gboolean auto_refresh(gpointer unused) {
    GdkWindow *window = gtk_widget_get_window(picker);
    if (session.target || !gtk_widget_get_mapped(picker) || !window ||
        (gdk_window_get_state(window) & GDK_WINDOW_STATE_ICONIFIED)) return G_SOURCE_CONTINUE;

    Window controls = stop && gtk_widget_get_realized(stop) ? GDK_WINDOW_XID(gtk_widget_get_window(stop)) : None;
    GPtrArray *snapshot = wm_list(self, controls);
    GHashTable *known = g_hash_table_new(g_direct_hash, g_direct_equal);
    for (guint i = 0; i < items->len; ++i) {
        Target *old = g_ptr_array_index(items, i);
        g_hash_table_insert(known, GSIZE_TO_POINTER(old->id), old);
    }
    for (guint i = 0; i < snapshot->len; ++i) {
        Target *item = g_ptr_array_index(snapshot, i);
        Target *old = g_hash_table_lookup(known, GSIZE_TO_POINTER(item->id));
        item->number = old && item->pid == old->pid ? old->number : ++last_number;
    }
    g_hash_table_unref(known);
    g_ptr_array_sort(snapshot, by_number);
    gboolean changed = snapshot->len != items->len;
    for (guint i = 0; !changed && i < snapshot->len; ++i)
        changed = !same_row(g_ptr_array_index(snapshot, i), g_ptr_array_index(items, i));
    if (changed) {
        Target *choice = selected();
        Window preferred = choice ? choice->id : None;
        GPtrArray *previous = items;
        items = snapshot;
        render_list(preferred, TRUE);
        g_ptr_array_free(previous, TRUE);
    } else g_ptr_array_free(snapshot, TRUE);
    return G_SOURCE_CONTINUE;
}
static void quit(void) { if (gtk_main_level()) gtk_main_quit(); }
static gboolean quit_signal(gpointer unused) { quit(); return G_SOURCE_REMOVE; }
static gboolean held;
static gint64 first_press;
static void reset_pin(void) {
    if (!session.target) return;
    Window previous = session.target->id;
    wm_restore(&session);
    update_tray_icon();
    first_press = 0;
    gtk_widget_hide(stop);
    reload_list(previous);
}
static void open_picker(void) {
    parked = FALSE;
    GtkWidget *window = session.target ? stop : picker;
    gtk_window_present(GTK_WINDOW(window));
    if (window == picker) gtk_widget_grab_focus(entry);
}
static void return_to_picker(void) {
    if (!session.target) return;
    reset_pin();
    open_picker();
}

/* X11 system-tray icons use XEmbed. Never hide the only window unless
 * the panel has actually embedded our icon, and recover if it undocks. */
G_GNUC_BEGIN_IGNORE_DEPRECATIONS
static GdkPixbuf *current_tray_art(void) {
    return session.target ? tray_active_art : tray_idle_art;
}
static void update_tray_icon(void) {
    GdkPixbuf *art = current_tray_art();
    if (tray_icon && art && (gtk_status_icon_get_storage_type(tray_icon) != GTK_IMAGE_PIXBUF ||
                            gtk_status_icon_get_pixbuf(tray_icon) != art))
        gtk_status_icon_set_from_pixbuf(tray_icon, art);
}
static gboolean has_tray(void) {
    return tray_icon && gtk_status_icon_is_embedded(tray_icon);
}
static void minimize_picker(void) {
    parked = FALSE;
    message("没有可用的系统托盘，已最小化到任务栏。", FALSE);
    gtk_window_iconify(GTK_WINDOW(picker));
    gtk_widget_show(picker);
}
static void tray_embedding_changed(GObject *icon, GParamSpec *spec, gpointer unused) {
    if (parked && !has_tray()) minimize_picker();
}
static void tray_popup(GtkStatusIcon *icon, guint button, guint time, gpointer unused) {
    gtk_menu_popup(GTK_MENU(tray_menu), NULL, NULL, gtk_status_icon_position_menu, icon, button, time);
}
static void create_tray(GdkPixbuf *icon) {
    tray_menu = g_object_ref_sink(gtk_menu_new());
    GtkWidget *open = gtk_menu_item_new_with_label("打开 WindowPin");
    GtkWidget *exit = gtk_menu_item_new_with_label("退出");
    gtk_menu_shell_append(GTK_MENU_SHELL(tray_menu), open);
    gtk_menu_shell_append(GTK_MENU_SHELL(tray_menu), exit);
    g_signal_connect_swapped(open, "activate", G_CALLBACK(open_picker), NULL);
    g_signal_connect_swapped(exit, "activate", G_CALLBACK(quit), NULL);
    gtk_widget_show_all(tray_menu);
    tray_icon = icon ? gtk_status_icon_new_from_pixbuf(icon) :
                       gtk_status_icon_new_from_icon_name("application-x-executable");
    gtk_status_icon_set_title(tray_icon, "WindowPin");
    gtk_status_icon_set_tooltip_text(tray_icon, "WindowPin — 左键打开，右键退出");
    g_signal_connect_swapped(tray_icon, "activate", G_CALLBACK(open_picker), NULL);
    g_signal_connect(tray_icon, "popup-menu", G_CALLBACK(tray_popup), NULL);
    g_signal_connect(tray_icon, "notify::embedded", G_CALLBACK(tray_embedding_changed), NULL);
}
static void destroy_tray(void) {
    parked = FALSE;
    if (tray_icon) gtk_status_icon_set_visible(tray_icon, FALSE);
    g_clear_object(&tray_icon);
    if (tray_menu) gtk_widget_destroy(tray_menu);
    g_clear_object(&tray_menu);
}
G_GNUC_END_IGNORE_DEPRECATIONS

static gboolean track_tray(gpointer unused) {
    Display *dpy = GDK_DISPLAY_XDISPLAY(gdk_display_get_default());
    Window owner = XGetSelectionOwner(dpy, tray_selection);
    if (owner != tray_owner) {
        if (parked) minimize_picker();
        destroy_tray();
        tray_owner = owner;
        /* On GTK 3 only create the XEmbed plug when a panel owns the tray.
         * This avoids first mapping it as an unembedded window and later
         * reparenting it when a panel appears. */
        if (owner != None) create_tray(current_tray_art());
    }
    return G_SOURCE_CONTINUE;
}

static gboolean close_window(GtkWidget *w, GdkEvent *event, gpointer unused) {
    reset_pin();
    if (has_tray()) {
        parked = TRUE;
        gtk_widget_hide(picker);
    } else {
        minimize_picker();
    }
    return TRUE;
}
static gboolean reopen_on_idle(gpointer unused) {
    open_picker();
    return G_SOURCE_REMOVE;
}
static GdkFilterReturn instance_event(GdkXEvent *raw, GdkEvent *event, gpointer unused) {
    XEvent *x = raw;
    if (x->type == ClientMessage && x->xclient.window == self &&
        x->xclient.message_type == open_request && x->xclient.format == 32) {
        g_idle_add(reopen_on_idle, NULL);
        return GDK_FILTER_REMOVE;
    }
    return GDK_FILTER_CONTINUE;
}
static gboolean claim_instance(GdkDisplay *display) {
    Display *dpy = GDK_DISPLAY_XDISPLAY(display);
    Atom single = XInternAtom(dpy, "_ZTOLH_WINDOWPIN_INSTANCE", False);
    open_request = XInternAtom(dpy, "_ZTOLH_WINDOWPIN_OPEN", False);
    gdk_x11_display_error_trap_push(display);
    XGrabServer(dpy);
    Window owner = XGetSelectionOwner(dpy, single);
    if (owner == None) {
        XSetSelectionOwner(dpy, single, self, CurrentTime);
        owner = XGetSelectionOwner(dpy, single);
    } else {
        XEvent event = {0};
        event.xclient.type = ClientMessage;
        event.xclient.window = owner;
        event.xclient.message_type = open_request;
        event.xclient.format = 32;
        XSendEvent(dpy, owner, False, NoEventMask, &event);
    }
    XUngrabServer(dpy);
    XFlush(dpy);
    return gdk_x11_display_error_trap_pop(display) == 0 && owner == self;
}
static gboolean tick(gpointer unused) {
    if (!session.target) return G_SOURCE_CONTINUE;
    PinResult result = wm_tick(&session, gtk_window_is_active(GTK_WINDOW(stop)));
    if (result != PIN_OK) return_to_picker();
    if (result == PIN_DENIED) message("窗口管理器拒绝了请求，请换个窗口或关闭全屏后重试。", TRUE);
    return G_SOURCE_CONTINUE;
}
static gboolean watch_escape(gpointer unused) {
    if (!session.target) return G_SOURCE_CONTINUE;
    gboolean down = wm_escape_down();
    if (down && !held) {
        gint64 now = g_get_monotonic_time();
        if (first_press && now - first_press <= 600000) return_to_picker();
        else first_press = now;
    }
    held = down;
    return G_SOURCE_CONTINUE;
}
static void update_mode(void) {
    show_text(button_text, gtk_switch_get_active(GTK_SWITCH(mode)) ? "全屏置顶" : "仅置顶");
}
static void start(void) {
    if (session.target) return;
    Target *target = selected();
    if (!target) { message("请选择列表中已有的窗口编号。", TRUE); return; }
    const char *error = wm_begin(&session, target, gtk_switch_get_active(GTK_SWITCH(mode)));
    if (error) { message(error, TRUE); return; }
    update_tray_icon();
    held = wm_escape_down(); first_press = 0;
    if (!stop) {
        stop = gtk_window_new(GTK_WINDOW_TOPLEVEL);
        gtk_window_set_title(GTK_WINDOW(stop), "WindowPin · 正在置顶");
        gtk_window_set_resizable(GTK_WINDOW(stop), FALSE);
        gtk_window_set_position(GTK_WINDOW(stop), GTK_WIN_POS_CENTER);
        gtk_window_set_default_size(GTK_WINDOW(stop), 380, -1);
        gtk_window_set_keep_above(GTK_WINDOW(stop), TRUE);
        GtkWidget *body = box(GTK_ORIENTATION_VERTICAL, 16);
        gtk_container_set_border_width(GTK_CONTAINER(body), 24);
        gtk_container_add(GTK_CONTAINER(stop), body);
        add(body, label("正在置顶", "heading"), FALSE);
        stop_title = clipped("", "title"); add(body, stop_title, FALSE);
        add(body, label(xwayland ? "可使用下方按钮还原窗口" : "连按两次 Esc 即可解除置顶并返回列表", "muted"), FALSE);
        GtkWidget *end = style(gtk_button_new_with_label("解除置顶并返回"), "primary");
        add(body, end, FALSE);
        g_signal_connect_swapped(end, "clicked", G_CALLBACK(return_to_picker), NULL);
        g_signal_connect(stop, "delete-event", G_CALLBACK(close_window), NULL);
    }
    show_text(stop_title, target->title);
    gtk_widget_hide(picker);
    gtk_window_iconify(GTK_WINDOW(stop));
    gtk_widget_show_all(stop);
}
static void activate_row(GtkListBox *list, GtkListBoxRow *row, gpointer unused) {
    gtk_list_box_select_row(list, row); start();
}
static gboolean key(GtkWidget *w, GdkEventKey *e, gpointer unused) {
    if (e->keyval == GDK_KEY_F5) { refresh(); return TRUE; }
    if ((e->state & GDK_CONTROL_MASK) && (e->keyval == GDK_KEY_f || e->keyval == GDK_KEY_F)) {
        gtk_widget_grab_focus(entry);
        gtk_editable_select_region(GTK_EDITABLE(entry), 0, -1); return TRUE;
    }
    if (gtk_widget_has_focus(entry) && (e->keyval == GDK_KEY_Up || e->keyval == GDK_KEY_Down)) {
        GtkListBoxRow *r = gtk_list_box_get_selected_row(GTK_LIST_BOX(rows));
        if (!r) return TRUE;
        int i = gtk_list_box_row_get_index(r) + (e->keyval == GDK_KEY_Down ? 1 : -1);
        if (i < 0) return TRUE;
        r = gtk_list_box_get_row_at_index(GTK_LIST_BOX(rows), i);
        if (r) {
            gtk_list_box_select_row(GTK_LIST_BOX(rows), r);
            GtkAllocation a; gtk_widget_get_allocation(GTK_WIDGET(r), &a);
            GtkAdjustment *scroll = gtk_list_box_get_adjustment(GTK_LIST_BOX(rows));
            if (scroll) gtk_adjustment_clamp_page(scroll, a.y, a.y + a.height);
        }
        return TRUE;
    }
    return FALSE;
}
static void build_ui(void) {
    GtkWidget *body = box(GTK_ORIENTATION_VERTICAL, 16);
    gtk_container_set_border_width(GTK_CONTAINER(body), 26);
    gtk_container_add(GTK_CONTAINER(picker), body);
    GtkWidget *header = box(GTK_ORIENTATION_HORIZONTAL, 14);
    add(body, header, FALSE);
    GdkPixbuf *icon = gdk_pixbuf_new_from_resource_at_scale("/windowpin/windowpin.png",44,44,TRUE,NULL);
    add(header, gtk_image_new_from_pixbuf(icon), FALSE);
    if (icon) g_object_unref(icon);
    GtkWidget *intro = box(GTK_ORIENTATION_VERTICAL, 4);
    add(header, intro, TRUE);
    GtkWidget *heading = box(GTK_ORIENTATION_HORIZONTAL, 12);
    add(heading, label("窗口置顶", "heading"), FALSE);
    GtkWidget *live = label("每 5 秒自动刷新", "badge");
    gtk_widget_set_valign(live, GTK_ALIGN_CENTER);
    add(heading, live, FALSE);
    add(intro, heading, FALSE);
    add(intro, label(xwayland ? "当前仅列出 XWayland 窗口，可切回工具解除置顶。" : "输入编号后按回车，或双击列表中的窗口。", "muted"), FALSE);
    GtkWidget *extras = action("显示隐藏窗口", EYE);
    gtk_widget_set_valign(extras, GTK_ALIGN_CENTER);
    g_signal_connect(extras, "toggled", G_CALLBACK(toggle_extras), NULL);
    add(header, extras, FALSE);
    GtkWidget *reload = action("刷新列表", REFRESH);
    gtk_widget_set_valign(reload, GTK_ALIGN_CENTER);
    gtk_widget_set_tooltip_text(reload, "立即刷新窗口列表（F5），也会每 5 秒自动刷新");
    add(header, reload, FALSE);
    GtkWidget *columns = box(GTK_ORIENTATION_HORIZONTAL, 20);
    add(body, columns, TRUE);
    GtkWidget *left = box(GTK_ORIENTATION_VERTICAL, 12);
    add(columns, left, TRUE);
    entry = gtk_search_entry_new();
    GtkWidget *search = gtk_overlay_new();
    gtk_container_add(GTK_CONTAINER(search), entry);
    search_hint = clipped("输入编号，或搜索窗口标题、应用名", "hint");
    gtk_widget_set_margin_start(search_hint, 41);
    gtk_overlay_add_overlay(GTK_OVERLAY(search), search_hint);
    gtk_overlay_set_overlay_pass_through(GTK_OVERLAY(search), search_hint, TRUE);
    atk_object_set_name(gtk_widget_get_accessible(entry), "窗口编号、标题或应用名");
    gtk_entry_set_max_length(GTK_ENTRY(entry), 256);
    gtk_widget_set_size_request(entry, 300, 44);
    add(left, search, FALSE);
    GtkWidget *scroller = style(gtk_scrolled_window_new(NULL,NULL), "card");
    gtk_scrolled_window_set_policy(GTK_SCROLLED_WINDOW(scroller), GTK_POLICY_NEVER, GTK_POLICY_AUTOMATIC);
    rows = gtk_list_box_new();
    gtk_list_box_set_selection_mode(GTK_LIST_BOX(rows), GTK_SELECTION_SINGLE);
    gtk_list_box_set_activate_on_single_click(GTK_LIST_BOX(rows), FALSE);
    GtkWidget *empty = label("没有匹配的窗口，列表会自动刷新，也可换个关键词", "muted");
    gtk_widget_set_halign(empty, GTK_ALIGN_CENTER);
    gtk_list_box_set_placeholder(GTK_LIST_BOX(rows), empty);
    gtk_container_add(GTK_CONTAINER(scroller), rows);
    add(left, scroller, TRUE);
    GtkWidget *card = style(box(GTK_ORIENTATION_VERTICAL, 9), "card");
    gtk_widget_set_size_request(card, 326, -1);
    add(columns, card, FALSE);
    GtkWidget *top = box(GTK_ORIENTATION_HORIZONTAL, 12);
    add(card, top, FALSE);
    add(top, label("窗口预览", "strong"), TRUE);
    badge = label("", "badge"); add(top, badge, FALSE);
    GtkWidget *viewport = style(box(GTK_ORIENTATION_VERTICAL, 0), "preview");
    gtk_widget_set_size_request(viewport, 286, 162);
    picture = gtk_image_new(); placeholder = label("", "muted");
    gtk_label_set_xalign(GTK_LABEL(placeholder), 0.5);
    add(viewport, picture, TRUE); add(viewport, placeholder, TRUE); add(card, viewport, TRUE);
    caption = clipped("", "strong"); resolution = label("", "muted");
    add(card, caption, FALSE); add(card, resolution, FALSE);
    add(card, gtk_separator_new(GTK_ORIENTATION_HORIZONTAL), FALSE);
    GtkWidget *line = box(GTK_ORIENTATION_HORIZONTAL, 12);
    gtk_widget_set_size_request(line, -1, 40);
    mode = gtk_switch_new();
    gtk_widget_set_valign(mode, GTK_ALIGN_CENTER);
    gtk_switch_set_active(GTK_SWITCH(mode), TRUE);
    GtkWidget *name = label("无边框全屏", "title");
    gtk_label_set_mnemonic_widget(GTK_LABEL(name), mode);
    add(line, name, TRUE); add(line, mode, FALSE); add(card, line, FALSE);
    go = style(action("全屏置顶", ENTER), "primary");
    gtk_widget_set_size_request(go, -1, 48);
    update_mode(); add(card, go, FALSE);
    GtkWidget *footer = box(GTK_ORIENTATION_HORIZONTAL, 14);
    status = clipped("", "muted"); add(footer, status, TRUE);
    add(footer, label(xwayland ? "XWayland   ·   Alt + Tab 切回还原" : "连按   Esc   Esc    解除并返回", "muted"), FALSE);
    GtkWidget *exit = style(gtk_button_new_with_label("退出"), "quit");
    gtk_widget_set_tooltip_text(exit, "彻底关闭 WindowPin；右上角 × 只收起窗口");
    g_signal_connect_swapped(exit, "clicked", G_CALLBACK(quit), NULL);
    add(footer, exit, FALSE);
    add(body, footer, FALSE);
    g_signal_connect(picker, "delete-event", G_CALLBACK(close_window), NULL);
    g_signal_connect(picker, "key-press-event", G_CALLBACK(key), NULL);
    g_signal_connect(rows, "row-selected", G_CALLBACK(on_select), NULL);
    g_signal_connect(rows, "row-activated", G_CALLBACK(activate_row), NULL);
    g_signal_connect_swapped(reload, "clicked", G_CALLBACK(refresh), NULL);
    g_signal_connect_swapped(entry, "changed", G_CALLBACK(filter), NULL);
    g_signal_connect_swapped(entry, "activate", G_CALLBACK(start), NULL);
    g_signal_connect_swapped(go, "clicked", G_CALLBACK(start), NULL);
    g_signal_connect_swapped(mode, "notify::active", G_CALLBACK(update_mode), NULL);
}

int main(int argc, char **argv) {
    if (argc == 2 && !strcmp(argv[1], "--version")) {
        g_print("WindowPin %s\n", WINDOWPIN_VERSION);
        return 0;
    }
    g_set_prgname("windowpin");
    g_set_application_name("WindowPin");
    gdk_set_allowed_backends("x11,wayland");
    if (!gtk_init_check(&argc, &argv)) {
        g_printerr("WindowPin 需要图形桌面，请登录 X11 会话后重试。\n"); return 1;
    }
    GdkDisplay *display = gdk_display_get_default();
    if (!GDK_IS_X11_DISPLAY(display)) {
        GtkWidget *dialog = gtk_message_dialog_new(NULL, GTK_DIALOG_MODAL, GTK_MESSAGE_INFO, GTK_BUTTONS_CLOSE,
            "当前桌面无法控制其他窗口。请使用 X11 会话，或在 XWayland 下选择 X11 应用。");
        gtk_dialog_run(GTK_DIALOG(dialog)); gtk_widget_destroy(dialog); return 1;
    }
    xwayland = g_getenv("WAYLAND_DISPLAY") || !g_strcmp0(g_getenv("XDG_SESSION_TYPE"),"wayland");
    wm_init();
    GtkCssProvider *css = gtk_css_provider_new();
    gtk_css_provider_load_from_resource(css, "/windowpin/style.css");
    gtk_style_context_add_provider_for_screen(gdk_screen_get_default(), GTK_STYLE_PROVIDER(css), GTK_STYLE_PROVIDER_PRIORITY_APPLICATION);
    g_object_unref(css);
    GdkPixbuf *icon = gdk_pixbuf_new_from_resource("/windowpin/windowpin.png", NULL);
    if (icon) gtk_window_set_default_icon(icon);
    picker = gtk_window_new(GTK_WINDOW_TOPLEVEL);
    gtk_window_set_title(GTK_WINDOW(picker), "WindowPin · 窗口持续置顶");
    gtk_window_set_position(GTK_WINDOW(picker), GTK_WIN_POS_CENTER);
    gtk_window_set_default_size(GTK_WINDOW(picker), 888, 586);
    gtk_widget_realize(picker);
    self = GDK_WINDOW_XID(gtk_widget_get_window(picker));
    if (!claim_instance(display)) {
        gtk_widget_destroy(picker);
        g_clear_object(&icon);
        return 0;
    }
    gdk_window_add_filter(gtk_widget_get_window(picker), instance_event, NULL);
    build_ui();
    tray_idle_art = icon;
    tray_active_art = gdk_pixbuf_new_from_resource("/windowpin/windowpin-tray.png", NULL);
    char selection[48];
    g_snprintf(selection, sizeof selection, "_NET_SYSTEM_TRAY_S%d",
        gdk_x11_screen_get_screen_number(gtk_widget_get_screen(picker)));
    tray_selection = XInternAtom(GDK_DISPLAY_XDISPLAY(display), selection, False);
    track_tray(NULL);
    guint tray_watch = g_timeout_add(300, track_tray, NULL);
    gtk_widget_show_all(picker); refresh();
    guint refresh_watch = g_timeout_add(5000, auto_refresh, NULL);
    g_unix_signal_add(SIGINT, quit_signal, NULL); g_unix_signal_add(SIGTERM, quit_signal, NULL);
    g_timeout_add(16, watch_escape, NULL); g_timeout_add(200, tick, NULL);
    gtk_main();
    wm_restore(&session);
    g_source_remove(tray_watch);
    g_source_remove(refresh_watch);
    destroy_tray();
    g_clear_object(&tray_idle_art);
    g_clear_object(&tray_active_art);
    gdk_window_remove_filter(gtk_widget_get_window(picker), instance_event, NULL);
    updating = TRUE; gtk_widget_destroy(picker);
    if (stop) gtk_widget_destroy(stop);
    g_ptr_array_free(items, TRUE);
    return 0;
}
