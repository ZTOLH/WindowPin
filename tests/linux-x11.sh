#!/bin/sh
# Run exclusively on an isolated Xvfb server created by the caller. Uses synthetic windows only.
set -eu
[ "${WINDOWPIN_TEST_XVFB:-}" = 1 ] || { echo 'Start a private Xvfb + Openbox first; set WINDOWPIN_TEST_XVFB=1'; exit 2; }
cd "$(dirname "$0")/.."
OUT=build/linux
app=${1:-$OUT/windowpin}
if [ ! -x "$OUT/demo" ]; then
    cc tests/x11-demo.c $(pkg-config --cflags --libs gtk+-3.0 cairo-xlib x11 xcomposite) -lm -o "$OUT/demo"
fi
"$OUT/demo" > "$OUT/target.id" &
samples=$!
trap 'kill "$samples" 2>/dev/null || true' EXIT
sleep 1
target=$(cat "$OUT/target.id")
geometry() { xdotool getwindowgeometry --shell "$target" | grep -E '^(X|Y|WIDTH|HEIGHT)='; }
flags() { xprop -id "$target" _NET_WM_STATE; }
initial=$(geometry)
launch() {
    "$app" & child=$!
    for n in $(seq 1 60); do
        picker=$(xdotool search --onlyvisible --name '^WindowPin' 2>/dev/null | head -n1)
        [ -z "$picker" ] || break
        sleep .15
    done
    test -n "$picker"
    xdotool windowactivate "$picker"
    sleep 1.6
}
expect_picker() {
    for n in $(seq 1 30); do
        kill -0 "$child"
        if xdotool search --onlyvisible --name '^WindowPin' 2>/dev/null | grep -qx "$picker"; then
            sleep .45
            return 0
        fi
        sleep .15
    done
    echo 'Original picker not visible'
    return 1
}
restore() {
    xdotool key --delay 110 Escape Escape
    expect_picker
    flags
    [ "$initial" = "$(geometry)" ] || { geometry; return 1; }
    if flags | grep -Eq 'ABOVE|FULLSCREEN'; then return 1; fi
}
echo "Test client: $target"; echo "$initial"
launch
"$OUT/demo" "$picker" "$OUT/preview-linux.png"
xdotool key --delay 110 Escape Escape
expect_picker
helper=$(xdotool search --name '^OverlayTest$' | head -n1)
[ -n "$helper" ]
xdotool key ctrl+f
xdotool type --delay 35 OverlayTest
xdotool key Return
sleep .5
expect_picker
if xprop -id "$helper" _NET_WM_STATE | grep -q ABOVE; then exit 1; fi
xdotool mousemove --window "$picker" 650 51 click 1
sleep .6
"$OUT/demo" "$picker" "$OUT/preview-hidden.png"
xdotool key Return
sleep .9
xprop -id "$helper" _NET_WM_STATE | grep -q ABOVE
restore
if xprop -id "$helper" _NET_WM_STATE | grep -q ABOVE; then exit 1; fi
xdotool mousemove --window "$picker" 650 51 click 1
sleep .35
echo 'PASS: idle Esc ignored, auxiliary excluded by default then selectable via toggle, same process returned'
xdotool windowactivate "$target"
xdotool windowactivate "$picker"
xdotool key F5
sleep .4
xdotool key ctrl+f 0 1 Return
sleep 1
flags; geometry
flags | grep -q '_NET_WM_STATE_ABOVE'
flags | grep -q '_NET_WM_STATE_FULLSCREEN'
[ "$(xdotool getdisplaygeometry)" = "$(geometry | sed -n 's/WIDTH=//p') $(geometry | sed -n 's/HEIGHT=//p')" ]
wmctrl -i -r "$target" -b remove,above,fullscreen
sleep .9
flags | grep -q '_NET_WM_STATE_ABOVE'
flags | grep -q '_NET_WM_STATE_FULLSCREEN'
restore
echo 'PASS: numbered choice, fullscreen, reassertion, global double Esc, restored state and bounds'
expect_picker
xdotool key ctrl+f
xdotool type --delay 50 'pindemo'
sleep .4
# The only GtkSwitch lives immediately above the primary button.
eval "$(xdotool getwindowgeometry --shell "$picker" | grep -E '^(WIDTH|HEIGHT)=')"
xdotool mousemove --window "$picker" $((WIDTH-66)) $((HEIGHT-145)) click 1
sleep .5
"$OUT/demo" "$picker" "$OUT/preview-filter.png"
xdotool key ctrl+f Return
sleep 1
flags; geometry
flags | grep -q '_NET_WM_STATE_ABOVE'
if flags | grep -q FULLSCREEN; then exit 1; fi
[ "$initial" = "$(geometry)" ]
restore
echo 'PASS: app search, switch off, topmost-only, no resize, double Esc restore'
xdotool mousemove --window "$picker" $((WIDTH-66)) $((HEIGHT-145)) click 1
sleep .4
wmctrl -i -r "$target" -b add,above
sleep .4
xdotool windowminimize "$target"
sleep .7
flags | grep -q HIDDEN
xdotool key F5
sleep .4
xdotool key ctrl+f
xdotool type --delay 40 'pindemo'
xdotool key Return
sleep 1
flags
flags | grep -q FULLSCREEN
if flags | grep -q HIDDEN; then exit 1; fi
xdotool keydown Escape
sleep .85
xdotool keyup Escape
sleep .3
kill -0 "$child"
flags | grep -q FULLSCREEN
xdotool key --delay 110 Escape Escape
expect_picker
flags
flags | grep -q HIDDEN
flags | grep -q ABOVE
if flags | grep -q FULLSCREEN; then exit 1; fi
echo 'PASS: held Esc ignored, minimized and initially above states restored'
xdotool windowactivate "$target"
wmctrl -i -r "$target" -b remove,above
sleep .4
xdotool windowactivate "$picker"
xdotool key F5
sleep .4
xdotool key ctrl+f 1 Return
sleep .6
kill "$samples"
sleep 1
expect_picker
xdotool key --delay 110 Escape Escape
expect_picker
xdotool windowactivate "$picker"
xdotool key alt+F4
sleep .8
if kill -0 "$child" 2>/dev/null; then echo 'Close did not exit'; exit 1; fi
wait "$child"
echo 'PASS: returned after target closed; same picker and process reused, explicit Close exits'
