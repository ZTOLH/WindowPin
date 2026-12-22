/* Synthetic X11 clients and a picker-only screenshot helper for Xvfb. */
#include <gtk/gtk.h>
#include <gdk/gdkx.h>
#include <X11/extensions/Xcomposite.h>
#include <X11/Xatom.h>
#include <stdlib.h>
#include <string.h>
#include <math.h>
#include <cairo-xlib.h>

static void sky(Display *d, Window w) {
    cairo_surface_t *s = cairo_xlib_surface_create(d, w, DefaultVisual(d, DefaultScreen(d)), 640, 360);
    cairo_t *cr = cairo_create(s);
    cairo_pattern_t *p = cairo_pattern_create_linear(0, 0, 0, 360);
    cairo_pattern_add_color_stop_rgb(p, 0, .03, .08, .24);
    cairo_pattern_add_color_stop_rgb(p, .55, .34, .38, .83);
    cairo_pattern_add_color_stop_rgb(p, .84, 1, .62, .55);
    cairo_set_source(cr, p); cairo_paint(cr); cairo_pattern_destroy(p);
    srand(42);
    cairo_set_source_rgb(cr, .89, .92, 1);
    for (int i=0; i<360; ++i) {
        cairo_arc(cr, rand()%640, rand()%260, .3+(rand()%10)*.12, 0, 6.29); cairo_fill(cr);
    }
    cairo_arc(cr, 505, 86, 35, 0, 6.29); cairo_fill(cr);
    cairo_set_source_rgb(cr,.14,.19,.45); cairo_arc(cr,493,74,34,0,6.29); cairo_fill(cr);
    for(int j=0;j<3;++j) {
        cairo_move_to(cr,0,360);
        for(int i=0;i<=640;++i) cairo_line_to(cr,i,230+31*j+24*sin(i*.014+j*1.8)+13*cos(i*.035+j*1.2)+(rand()%5));
        cairo_line_to(cr,640,360); cairo_close_path(cr);
        cairo_set_source_rgb(cr,.22-.09*j,.24-.09*j,.51-.17*j); cairo_fill(cr);
    }
    cairo_destroy(cr); cairo_surface_destroy(s); XFlush(d);
}
int main(int argc, char **argv) {
    if (argc == 3) {
        gtk_init(&argc, &argv);
        GdkWindow *w = gdk_x11_window_foreign_new_for_display(gdk_display_get_default(), strtoul(argv[1],NULL,0));
        if (!w) return 3;
        GdkPixbuf *image = gdk_pixbuf_get_from_window(w, 0, 0, gdk_window_get_width(w), gdk_window_get_height(w));
        return image && gdk_pixbuf_save(image, argv[2], "png", NULL, NULL) ? 0 : 4;
    }
    Display *d = XOpenDisplay(NULL);
    Window root = DefaultRootWindow(d);
    XCompositeRedirectSubwindows(d, root, CompositeRedirectAutomatic);
    const char *names[] = {"短片素材合集", "旅行笔记.md", "设计参考", "项目进度表.ods", "产品演示.odp", "巡游星河  ·  纪录片"};
    const char *apps[] = {"Files", "Text Editor", "Firefox", "LibreOffice Calc", "LibreOffice Impress", "PinDemo"};
    Window helper = XCreateSimpleWindow(d,root,12,12,128,72,0,0,0x142854);
    XStoreName(d,helper,"OverlayTest");
    Atom skip=XInternAtom(d,"_NET_WM_STATE_SKIP_TASKBAR",False);
    XChangeProperty(d,helper,XInternAtom(d,"_NET_WM_STATE",False),XA_ATOM,32,PropModeReplace,(unsigned char*)&skip,1);
    XMapWindow(d,helper);
    Window last=0;
    for (int i=0;i<6;i++) {
        Window w = XCreateSimpleWindow(d,root,48+20*i,40+15*i,640,360,0,0,0x142854);
        last=w;
        XClassHint hint={(char*)"sample", (char*)apps[i]}; XSetClassHint(d,w,&hint);
        XStoreName(d,w,apps[i]);
        XChangeProperty(d,w,XInternAtom(d,"_NET_WM_NAME",False),XInternAtom(d,"UTF8_STRING",False),8,
                        PropModeReplace,(const unsigned char*)names[i],strlen(names[i]));
        XSelectInput(d,w,ExposureMask); XMapWindow(d,w);
    }
    printf("%lu\n",last); fflush(stdout);
    for (;;) { XEvent e; XNextEvent(d,&e); if (e.type==Expose && !e.xexpose.count) sky(d,e.xexpose.window); }
}

