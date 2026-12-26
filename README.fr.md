[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · **Français** · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — épingler une fenêtre au premier plan

Choisissez une fenêtre par numéro ou titre et appuyez sur Entrée pour la maintenir au-dessus des autres. Mode plein écran sans bordure et retour par double Échap en 0,6 s. Versions Windows et Linux X11.

## Fonctionnalités principales

- Sélection par index, titre ou application ; Ctrl+F rechercher, F5 actualiser, ↑/↓ naviguer, aperçu en direct
- Épinglage au premier plan ou plein écran sans bordure sur l'écran cible ; maintien toutes les 200 ms
- L'aperçu Windows 2.1 ajoute le masquage dans la barre d'état, la restauration, la minimisation et l'envoi à l'arrière-plan
- Affichage/masquage des fenêtres auxiliaires ; titres et aperçus restent strictement locaux

## Démarrage rapide

Windows : téléchargez `WindowPin.exe` ou l'installateur depuis [Releases](https://github.com/ZTOLH/WindowPin/releases).
Linux x86-64 / X11 (GTK 3.24, XComposite, WM compatible EWMH) :
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu : `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Double `Échap` en 0,6 s pour désépingler et revenir à la liste ; sous Windows, quittez via l'icône de la barre d'état.

## Prérequis

Windows 10/11 avec .NET Framework 4.x ; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH et polices CJK.

## Notes

- Les binaires Windows ne sont pas signés : vérifiez le SHA-256. Aucun démarrage automatique ni service d'arrière-plan.
- Linux ne prend en charge que X11 ; les fenêtres Wayland natives ne sont pas contrôlables.

## Licence et crédits

Voir les mentions du dépôt ; scripts de build : `build-windows.ps1`, `build-linux.sh`.

---

Pour tous les détails, captures et notes techniques, voir [Documentation complète en chinois](README.md)
