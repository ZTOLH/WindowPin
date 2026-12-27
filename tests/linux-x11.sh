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
child= tray_host=
cleanup() {
    for pid in "$child" "$tray_host" "$samples"; do
        if [ -n "$pid" ]; then kill "$pid" 2>/dev/null || true; fi
    done
}
trap cleanup EXIT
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
# An absent query must become actionable after renaming an external window, without F5 or retyping.
xdotool key ctrl+f
xdotool type 'AutoRefreshFixture'
wmctrl -i -r "$target" -N 'AutoRefreshFixture'
sleep 5.4
xdotool key Return
sleep .9
flags | grep -q '_NET_WM_STATE_ABOVE'
restore
wmctrl -i -r "$target" -N '巡游星河  ·  纪录片'
echo 'PASS: five-second refresh picks up a changed title and preserves the active search'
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
xdotool mousemove --window "$picker" $((WIDTH-66)) $((HEIGHT-158)) click 1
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
xdotool mousemove --window "$picker" $((WIDTH-66)) $((HEIGHT-158)) click 1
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
expect_minimized() {
    for n in $(seq 1 40); do
        kill -0 "$child"
        if xprop -id "$picker" _NET_WM_STATE | grep -q _NET_WM_STATE_HIDDEN; then return 0; fi
        sleep .15
    done
    echo 'Picker was not minimized into the taskbar'
    return 1
}
expect_minimized
xdotool windowactivate "$picker"
expect_picker
echo 'PASS: X without tray minimizes to the taskbar; activating the original X11 window restores it'

cc -Wall -Wextra -Wno-unused-parameter -Werror tests/x11-tray-host.c \
    $(pkg-config --cflags --libs gtk+-3.0 x11) -o "$OUT/test-tray"
start_tray() {
    "$OUT/test-tray" > "$OUT/tray.log" &
    tray_host=$!
    for n in $(seq 1 40); do
        kill -0 "$tray_host"
        if grep -q '^DOCKED$' "$OUT/tray.log"; then
            tray_id=$(awk '/^READY / {print $2}' "$OUT/tray.log")
            sleep .45
            return 0
        fi
        sleep .15
    done
    echo 'WindowPin did not dock its notification icon'; cat "$OUT/tray.log"
    return 1
}
expect_parked() {
    for n in $(seq 1 30); do
        kill -0 "$child"
        if ! xdotool search --onlyvisible --name '^WindowPin' 2>/dev/null | grep -qx "$picker"; then
            if ! xprop -id "$picker" _NET_WM_STATE | grep -q _NET_WM_STATE_HIDDEN; then return 0; fi
        fi
        sleep .15
    done
    echo 'Picker was not parked in the tray'
    return 1
}
close_to_tray() {
    xdotool windowactivate --sync "$picker"
    xdotool key alt+F4
    expect_parked
}
start_tray
echo 'Checking tray close and reopen'
close_to_tray
xdotool mousemove --window "$tray_id" 12 12 click 1
expect_picker
echo 'Checking repeat close and repeat launch'
close_to_tray
# A second launcher (e.g. clicking the pinned shortcut) must exit on its own.
timeout 5 "$app"
expect_picker
[ "$(grep -c '^DOCKED$' "$OUT/tray.log")" = 1 ]
echo 'PASS: repeated X parks picker, tray click and second launch reopen the same window, original tray icon retained'
close_to_tray
kill "$tray_host"; wait "$tray_host" || true; tray_host=
expect_minimized
xdotool windowactivate --sync "$picker"
expect_picker
echo 'PASS: losing the tray host while parked recovers the picker to the taskbar'
start_tray
close_to_tray
xdotool mousemove --window "$tray_id" 12 12 click 3
sleep .5
xdotool key End Return
for n in $(seq 1 30); do
    if ! kill -0 "$child" 2>/dev/null; then break; fi
    sleep .15
done
if kill -0 "$child" 2>/dev/null; then echo 'Explicit tray exit did not exit'; exit 1; fi
wait "$child"; child=
echo 'PASS: explicit tray Exit terminates the picker'
