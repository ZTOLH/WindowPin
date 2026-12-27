#!/bin/sh
set -eu
cd "$(dirname "$0")"
version='2.1.0-preview.12'
case "$version" in *-*) package_version="${version%%-*}~${version#*-}";; *) package_version="$version";; esac
out=build/linux
mkdir -p "$out"
glib-compile-resources --sourcedir=assets --sourcedir=src/linux --generate-source \
    --target="$out/resources.c" src/linux/resources.xml
flags=$(pkg-config --cflags --libs gtk+-3.0 gdk-x11-3.0 cairo-xlib xcomposite x11)
# pkg-config returns a whitespace-separated list of compiler and linker arguments.
# shellcheck disable=SC2086
${CC:-cc} -std=c11 -Wall -Wextra -Wno-unused-parameter -Werror -O2 -fPIE -pie \
    -DWINDOWPIN_VERSION=\"$version\" -D_FORTIFY_SOURCE=2 -fstack-protector-strong -Wl,-z,relro,-z,now -s \
    src/linux/wm.c src/linux/windowpin.c "$out/resources.c" $flags -o "$out/windowpin"
if [ "${1:-}" = '--portable' ]; then exit 0; fi
arch=$(dpkg --print-architecture)
pkg=$(mktemp -d "$out/package.XXXXXXXX")
install -d -m 755 "$pkg/DEBIAN" "$pkg/usr/bin" "$pkg/usr/share/applications" "$pkg/usr/share/icons/hicolor/256x256/apps"
install -m 755 "$out/windowpin" "$pkg/usr/bin/windowpin"
install -m 644 packaging/windowpin.desktop "$pkg/usr/share/applications/windowpin.desktop"
install -m 644 assets/windowpin.png "$pkg/usr/share/icons/hicolor/256x256/apps/windowpin.png"
install -Dm644 LICENSE "$pkg/usr/share/doc/windowpin/copyright"
cat > "$pkg/DEBIAN/control" <<CTRL
Package: windowpin
Version: $package_version
Architecture: $arch
Maintainer: ZTOLH <ZTOLH@users.noreply.github.com>
Section: utils
Priority: optional
Depends: libc6 (>= 2.34), libgtk-3-0 (>= 3.24) | libgtk-3-0t64 (>= 3.24), libglib2.0-0 (>= 2.56) | libglib2.0-0t64 (>= 2.56), libgdk-pixbuf-2.0-0, libcairo2, libatk1.0-0 | libatk1.0-0t64, libx11-6, libxcomposite1
Description: WindowPin window picker and always-on-top utility for X11
 Select a window by number or title, keep it above other windows with
 optional fullscreen, then double-tap Escape to restore and pick again.
CTRL
chmod 755 "$pkg"
dpkg-deb --root-owner-group -Zgzip --build "$pkg" "$out/windowpin_${package_version}_${arch}.deb"
