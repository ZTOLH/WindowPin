#include "wm.h"
#include <X11/Xatom.h>
#include <X11/keysym.h>
#include <X11/extensions/Xcomposite.h>
#include <cairo-xlib.h>
#include <string.h>

/* XIDs can disappear between any two requests. Trap errors per operation, and
 * recheck the window manager's client list and PID before changing a target. */
static GdkDisplay *gdk;
static Display *dpy;
static Window root;
static KeyCode escape;
static gboolean composite;
static Atom clients, stacking, supported, title, utf8, pid, current_desktop, desktop;
static Atom state, above, below, full, hidden, skip, active, restack, type, dock, background;

static Atom atom(const char *name) { return gdk_x11_get_xatom_by_name_for_display(gdk, name); }
static void trap(void) { gdk_x11_display_error_trap_push(gdk); }
static gboolean done(void) { return gdk_x11_display_error_trap_pop(gdk) == 0; }

void wm_init(void) {
    gdk = gdk_display_get_default();
    dpy = GDK_DISPLAY_XDISPLAY(gdk);
    root = DefaultRootWindow(dpy);
    escape = XKeysymToKeycode(dpy, XK_Escape);
    int event, error, major, minor;
    composite = XCompositeQueryExtension(dpy, &event, &error) &&
        XCompositeQueryVersion(dpy, &major, &minor) && (major > 0 || minor >= 2);
    clients = atom("_NET_CLIENT_LIST"); stacking = atom("_NET_CLIENT_LIST_STACKING");
    supported = atom("_NET_SUPPORTED"); title = atom("_NET_WM_NAME"); utf8 = atom("UTF8_STRING");
    pid = atom("_NET_WM_PID"); desktop = atom("_NET_WM_DESKTOP"); current_desktop = atom("_NET_CURRENT_DESKTOP");
    state = atom("_NET_WM_STATE"); above = atom("_NET_WM_STATE_ABOVE"); below = atom("_NET_WM_STATE_BELOW");
    full = atom("_NET_WM_STATE_FULLSCREEN"); hidden = atom("_NET_WM_STATE_HIDDEN");
    skip = atom("_NET_WM_STATE_SKIP_TASKBAR"); active = atom("_NET_ACTIVE_WINDOW");
    restack = atom("_NET_RESTACK_WINDOW"); type = atom("_NET_WM_WINDOW_TYPE");
    dock = atom("_NET_WM_WINDOW_TYPE_DOCK"); background = atom("_NET_WM_WINDOW_TYPE_DESKTOP");
}

/* Only inspect Esc's bit. No grabs: the foreground app still gets its events. */
gboolean wm_escape_down(void) {
    char map[32];
    return escape && XQueryKeymap(dpy, map) && ((unsigned char)map[escape/8] & (1u << (escape%8)));
}

static void *property(Window id, Atom key, Atom kind, int bits, unsigned long *count) {
    Atom actual; int format; unsigned long bytes;
    unsigned char *data = NULL;
    if (XGetWindowProperty(dpy, id, key, 0, 8192, False, kind, &actual, &format, count,
                           &bytes, &data) != Success || actual != kind || format != bits) {
        if (data) XFree(data);
        *count = 0;
        return NULL;
    }
    return data;
}

static unsigned long number(Window id, Atom key, unsigned long fallback) {
    unsigned long count, *p = property(id, key, XA_CARDINAL, 32, &count);
    unsigned long result = count ? p[0] : fallback;
    if (p) XFree(p);
    return result;
}

static gboolean contains(unsigned long *data, unsigned long count, unsigned long item) {
    for (unsigned long i = 0; i < count; ++i) if (data[i] == item) return TRUE;
    return FALSE;
}

static gboolean supports(Atom feature) {
    unsigned long n, *features = property(root, supported, XA_ATOM, 32, &n);
    gboolean result = contains(features, n, feature);
    if (features) XFree(features);
    return result;
}

static void release(gpointer data) {
    Target *t = data; g_free(t->title); g_free(t->app); g_free(t);
}

static char *text(const char *value) {
    char *s = g_utf8_make_valid(value ? value : "", -1);
    g_strdelimit(s, "\r\n\t", ' ');
    return g_strstrip(s);
}

static Target *describe(Window id, unsigned long current) {
    unsigned long desk = number(id, desktop, current);
    if (desk != current && desk != 0xffffffffUL) return NULL;
    unsigned long n;
    Atom *types = property(id, type, XA_ATOM, 32, &n);
    gboolean ignore = contains(types, n, dock) || contains(types, n, background);
    gboolean auxiliary = contains(types, n, atom("_NET_WM_WINDOW_TYPE_UTILITY")) ||
        contains(types, n, atom("_NET_WM_WINDOW_TYPE_TOOLBAR")) ||
        contains(types, n, atom("_NET_WM_WINDOW_TYPE_NOTIFICATION")) ||
        contains(types, n, atom("_NET_WM_WINDOW_TYPE_SPLASH"));
    if (types) XFree(types);
    Atom *flags = property(id, state, XA_ATOM, 32, &n);
    auxiliary |= contains(flags, n, skip);
    gboolean minimized = contains(flags, n, hidden);
    if (flags) XFree(flags);
    if (ignore) return NULL;
    // Iconic windows belong in the normal list; their parked geometry is meaningless.
    if (!minimized && !auxiliary) {
        XWindowAttributes a;
        if (!XGetWindowAttributes(dpy, id, &a)) return NULL;
        int x, y; Window child;
        if (XTranslateCoordinates(dpy, id, root, 0, 0, &x, &y, &child))
            auxiliary = a.width < 24 || a.height < 24 || x + a.width <= 0 || y + a.height <= 0 ||
                        x >= WidthOfScreen(a.screen) || y >= HeightOfScreen(a.screen);
    }
    char *name = property(id, title, utf8, 8, &n);
    if (!name) XFetchName(dpy, id, &name);
    char *caption = text(name);
    if (name) XFree(name);
    if (!*caption) { g_free(caption); return NULL; }
    Target *t = g_new0(Target, 1);
    t->auxiliary = auxiliary;
    t->id = id; t->title = caption; t->pid = number(id, pid, 0); t->minimized = minimized;
    XClassHint hint = {0};
    if (XGetClassHint(dpy, id, &hint)) {
        t->app = text(hint.res_class ? hint.res_class : hint.res_name);
        if (hint.res_class) XFree(hint.res_class);
        if (hint.res_name) XFree(hint.res_name);
    } else t->app = g_strdup("X11");
    return t;
}

GPtrArray *wm_list(Window self, Window controls) {
    GPtrArray *helpers = g_ptr_array_new();
    GPtrArray *list = g_ptr_array_new_with_free_func(release);
    unsigned long n;
    Window *ids = property(root, stacking, XA_WINDOW, 32, &n);
    if (!ids) ids = property(root, clients, XA_WINDOW, 32, &n);
    unsigned long current = number(root, current_desktop, 0);
    while (n) {
        Window id = ids[--n];
        if (id == self || id == controls) continue;
        trap();
        Target *item = describe(id, current);
        gboolean ok = done();
        if (!item) continue;
        if (!ok) { release(item); continue; }
        if (item->auxiliary) g_ptr_array_add(helpers, item);
        else g_ptr_array_add(list, item);
    }
    if (ids) XFree(ids);
    for (guint i=0; i<helpers->len; ++i) g_ptr_array_add(list, g_ptr_array_index(helpers,i));
    g_ptr_array_free(helpers, TRUE);
    for (guint i=0; i<list->len; ++i) ((Target *)g_ptr_array_index(list,i))->number = i+1;
    return list;
}

static gboolean valid(Target *t) {
    unsigned long n;
    Window *ids = property(root, clients, XA_WINDOW, 32, &n);
    if (!ids) ids = property(root, stacking, XA_WINDOW, 32, &n);
    gboolean result = contains(ids, n, t->id);
    if (ids) XFree(ids);
    return result && (!t->pid || number(t->id, pid, 0) == t->pid);
}

/* Read only a named window pixmap. Never fall back to a screenshot of the
 * screen rectangle: another application's surface might be covering it. */
GdkPixbuf *wm_preview(Target *t, int width, int height, GdkRectangle *monitor) {
    XWindowAttributes a;
    trap();
    gboolean exists = valid(t) && XGetWindowAttributes(dpy, t->id, &a);
    int x = 0, y = 0; Window child;
    if (exists) XTranslateCoordinates(dpy, t->id, root, a.width / 2, a.height / 2, &x, &y, &child);
    if (!done() || !exists) return NULL;
    int scale = gdk_window_get_scale_factor(gdk_get_default_root_window());
    GdkMonitor *m = gdk_display_get_monitor_at_point(gdk, x / scale, y / scale);
    if (m) {
        gdk_monitor_get_geometry(m, monitor);
        monitor->width *= gdk_monitor_get_scale_factor(m);
        monitor->height *= gdk_monitor_get_scale_factor(m);
    }
    if (a.map_state != IsViewable || !composite || a.width <= 0 || a.height <= 0) return NULL;
    trap();
    Pixmap pixmap = XCompositeNameWindowPixmap(dpy, t->id);
    gboolean temporary = FALSE;
    if (!done() || !pixmap) {
        /* With a reparenting WM the compositor often only redirects the frame.
         * Ask for this client's backing store instead of reading the frame or
         * the root window. Balance our redirect even if naming the pixmap fails. */
        trap();
        XCompositeRedirectWindow(dpy, t->id, CompositeRedirectAutomatic);
        if (!done()) return NULL;
        temporary = TRUE;
        trap();
        pixmap = XCompositeNameWindowPixmap(dpy, t->id);
        if (!done() || !pixmap) {
            trap(); XCompositeUnredirectWindow(dpy, t->id, CompositeRedirectAutomatic); done();
            return NULL;
        }
    }
    trap();
    double factor = MIN((double)width / a.width, (double)height / a.height);
    int w = MAX(1, (int)(factor*a.width)), h = MAX(1, (int)(factor*a.height));
    cairo_surface_t *src = cairo_xlib_surface_create(dpy, pixmap, a.visual, a.width, a.height);
    cairo_surface_t *dest = cairo_image_surface_create(CAIRO_FORMAT_RGB24, w, h);
    cairo_t *cr = cairo_create(dest);
    cairo_scale(cr, factor, factor);
    cairo_set_source_surface(cr, src, 0, 0);
    cairo_pattern_set_filter(cairo_get_source(cr), CAIRO_FILTER_BILINEAR);
    cairo_paint(cr);
    GdkPixbuf *result = cairo_status(cr) == CAIRO_STATUS_SUCCESS ? gdk_pixbuf_get_from_surface(dest,0,0,w,h) : NULL;
    cairo_destroy(cr); cairo_surface_destroy(dest); cairo_surface_destroy(src);
    XFreePixmap(dpy, pixmap);
    if (temporary) XCompositeUnredirectWindow(dpy, t->id, CompositeRedirectAutomatic);
    if (!done()) g_clear_object(&result);
    return result;
}

static void request(Window id, Atom message, long a, long b, long c, long d) {
    XEvent event = {0};
    event.xclient.type = ClientMessage;
    event.xclient.window = id;
    event.xclient.message_type = message;
    event.xclient.format = 32;
    event.xclient.data.l[0] = a; event.xclient.data.l[1] = b;
    event.xclient.data.l[2] = c; event.xclient.data.l[3] = d;
    XSendEvent(dpy, root, False, SubstructureRedirectMask | SubstructureNotifyMask, &event);
}
static void change(Window id, Atom flag, gboolean set) {
    request(id, state, set ? 1 : 0, flag, 0, 2);
}

const char *wm_begin(Pin *p, Target *item, gboolean fullscreen) {
    if (!supports(above)) return "此窗口管理器不支持置顶。";
    if (fullscreen && !supports(full)) return "不支持全屏，请关闭全屏开关重试。";
    trap();
    gboolean alive = valid(item);
    unsigned long n; Atom *flags = property(item->id, state, XA_ATOM, 32, &n);
    if (!done() || !alive) {
        if (flags) XFree(flags);
        return "窗口已关闭，请按 F5 刷新。";
    }
    *p = (Pin){ .target=item, .full=fullscreen, .was_full=contains(flags,n,full),
        .was_above=contains(flags,n,above), .was_below=contains(flags,n,below),
        .was_minimized=contains(flags,n,hidden) };
    if (flags) XFree(flags);
    trap();
    request(item->id, active, 2, gtk_get_current_event_time(), 0, 0);
    if (p->was_below) change(item->id, below, FALSE);
    if (fullscreen && !p->was_full) change(item->id, full, TRUE);
    if (!p->was_above) change(item->id, above, TRUE);
    if (!done()) { wm_restore(p); return "无法置顶，请按 F5 刷新。"; }
    return NULL;
}

PinResult wm_tick(Pin *p, gboolean controls_active) {
    Target *t = p->target;
    trap();
    if (!valid(t)) { done(); return PIN_CLOSED; }
    unsigned long n; Atom *flags = property(t->id, state, XA_ATOM, 32, &n);
    gboolean minimized = contains(flags, n, hidden);
    gboolean keep_above = contains(flags, n, above), is_full = contains(flags, n, full);
    if (flags) XFree(flags);
    if (!controls_active && !minimized) {
        if (!keep_above) change(t->id, above, TRUE);
        if (p->full && !is_full) change(t->id, full, TRUE);
        if (!keep_above || (p->full && !is_full)) p->misses++;
        else p->misses = 0;
        if (supports(restack)) request(t->id, restack, 2, None, Above, 0);
    }
    if (!done()) return PIN_CLOSED;
    return p->misses >= 10 ? PIN_DENIED : PIN_OK;
}

void wm_restore(Pin *p) {
    if (!p->target) return;
    trap();
    if (valid(p->target)) {
        Window id = p->target->id;
        if (p->full) change(id, full, p->was_full);
        change(id, above, p->was_above);
        if (p->was_below) change(id, below, TRUE);
        if (p->was_minimized) XIconifyWindow(dpy, id, DefaultScreen(dpy));
    }
    done();
    *p = (Pin){0};
}
