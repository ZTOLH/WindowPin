#pragma once
#include <gtk/gtk.h>
#include <gdk/gdkx.h>

typedef struct {
    Window id;
    unsigned long pid;
    char *title, *app;
    guint number;
    gboolean minimized, auxiliary;
} Target;

typedef struct {
    Target *target;
    gboolean full, was_full, was_above, was_below, was_minimized;
    guint misses;
} Pin;

typedef enum { PIN_OK, PIN_CLOSED, PIN_DENIED } PinResult;

void wm_init(void);
GPtrArray *wm_list(Window self, Window controls);
GdkPixbuf *wm_preview(Target *item, int width, int height, GdkRectangle *monitor);
gboolean wm_escape_down(void);
const char *wm_begin(Pin *pin, Target *item, gboolean full);
PinResult wm_tick(Pin *pin, gboolean controls_active);
void wm_restore(Pin *pin);
