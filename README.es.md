[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · **Español** · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — fijar ventana siempre encima

Elige una ventana por número o título y pulsa Enter para mantenerla siempre encima. Incluye pantalla completa sin bordes y restaura con doble Esc en 0,6 s. Disponible para Windows y Linux X11.

## Funciones principales

- Selección por índice, título o aplicación; Ctrl+F buscar, F5 actualizar, ↑/↓ navegar, vista previa en vivo
- Fijar encima o pantalla completa sin bordes en el monitor de la ventana; se mantiene cada 200 ms
- La vista previa de Windows 2.1 añade ocultar en bandeja, restaurar, minimizar y enviar al fondo
- Muestra u oculta ventanas auxiliares; títulos y vistas previas solo se usan localmente

## Inicio rápido

Windows: descarga `WindowPin.exe` o el instalador desde [Releases](https://github.com/ZTOLH/WindowPin/releases) y ejecútalo.
Linux x86-64 / X11 (GTK 3.24, XComposite, gestor con EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pulsa `Esc` dos veces en 0,6 s para desfijar y volver a la lista; en Windows, sal desde el icono de bandeja.

## Requisitos

Windows 10/11 con .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH y fuentes CJK.

## Notas

- Los binarios de Windows no están firmados; verifica SHA-256. No añade inicio automático ni servicios en segundo plano.
- Linux solo admite sesiones X11; no controla ventanas Wayland nativas.

## Licencia y créditos

Consulte los avisos del repositorio; scripts de compilación: `build-windows.ps1`, `build-linux.sh`.

---

Para detalles completos, capturas y notas técnicas, consulte [Documentación completa en chino](README.md)
