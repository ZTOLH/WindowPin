#include <gtk/gtk.h>
#include <gtk/gtkx.h>
#include <gdk/gdkx.h>
#include <X11/Xatom.h>
#include <stdio.h>

/* An XEmbed panel fixture. Used only on the test's isolated display. */
static GtkWidget *slot;
static Atom opcode;

static void embedded(GtkSocket *socket, gpointer unused) {
    puts("DOCKED");
    fflush(stdout);
}

static gboolean unplugged(GtkSocket *socket, gpointer unused) {
    return TRUE;  /* The panel socket survives an icon undocking. */
}

static GdkFilterReturn dock(GdkXEvent *raw, GdkEvent *event, gpointer unused) {
    XEvent *x = raw;
    if (x->type == ClientMessage && x->xclient.message_type == opcode &&
        x->xclient.format == 32 && x->xclient.data.l[1] == 0) {
        gtk_socket_add_id(GTK_SOCKET(slot), (Window)x->xclient.data.l[2]);
        return GDK_FILTER_REMOVE;
    }
    return GDK_FILTER_CONTINUE;
}

int main(int argc, char **argv) {
    gtk_init(&argc, &argv);
    GdkDisplay *display = gdk_display_get_default();
    Display *x11 = GDK_DISPLAY_XDISPLAY(display);
    int screen = DefaultScreen(x11);
    char selection[48];
    g_snprintf(selection, sizeof selection, "_NET_SYSTEM_TRAY_S%d", screen);
    Atom owner = XInternAtom(x11, selection, False);
    if (XGetSelectionOwner(x11, owner) != None) return 2;
    opcode = XInternAtom(x11, "_NET_SYSTEM_TRAY_OPCODE", False);
    GtkWidget *host = gtk_window_new(GTK_WINDOW_TOPLEVEL);
    gtk_window_set_title(GTK_WINDOW(host), "Synthetic XEmbed Tray");
    gtk_window_set_decorated(GTK_WINDOW(host), FALSE);
    gtk_window_set_skip_taskbar_hint(GTK_WINDOW(host), TRUE);
    gtk_window_set_keep_above(GTK_WINDOW(host), TRUE);
    gtk_window_move(GTK_WINDOW(host), 4, 4);
    gtk_widget_set_size_request(host, 32, 32);
    slot = gtk_socket_new();
    gtk_container_add(GTK_CONTAINER(host), slot);
    g_signal_connect(slot, "plug-added", G_CALLBACK(embedded), NULL);
    g_signal_connect(slot, "plug-removed", G_CALLBACK(unplugged), NULL);
    gtk_widget_show_all(host);
    GdkWindow *window = gtk_widget_get_window(host);
    Window id = GDK_WINDOW_XID(window);
    gdk_window_add_filter(window, dock, NULL);
    XSetSelectionOwner(x11, owner, id, CurrentTime);
    if (XGetSelectionOwner(x11, owner) != id) return 3;
    XEvent announce = {0};
    announce.xclient.type = ClientMessage;
    announce.xclient.window = RootWindow(x11, screen);
    announce.xclient.message_type = XInternAtom(x11, "MANAGER", False);
    announce.xclient.format = 32;
    announce.xclient.data.l[1] = owner;
    announce.xclient.data.l[2] = id;
    XSendEvent(x11, announce.xclient.window, False, StructureNotifyMask, &announce);
    XFlush(x11);
    printf("READY %lu\n", id);
    fflush(stdout);
    gtk_main();
    return 0;
}
