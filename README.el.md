[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · **Ελληνικά** · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Εργαλείο διατήρησης παραθύρου στην κορυφή

Επιλέξτε ένα παράθυρο με αριθμό ή τίτλο και πατήστε Enter για να το κρατήσετε στην κορυφή. Περιλαμβάνει πλήρη οθόνη χωρίς πλαίσιο και επαναφορά με διπλό Esc εντός 0,6 s. Διαθέσιμο για Windows και Linux X11.

## Κύρια χαρακτηριστικά

- Επιλογή με βάση τον αριθμό, τον τίτλο ή το όνομα εφαρμογής· Ctrl+F αναζήτηση, F5 ανανέωση, ↑/↓ πλοήγηση, ζωντανή προεπισκόπηση
- Καρφίτσωμα στην κορυφή ή μετάβαση σε πλήρη οθόνη χωρίς πλαίσιο στην οθόνη στόχο· η κατάσταση διατηρείται κάθε 200 ms
- Η προεπισκόπηση Windows 2.1 προσθέτει απόκρυψη στη γραμμή εργασιών, επαναφορά, ελαχιστοποίηση και αποστολή στο παρασκήνιο
- Τα βοηθητικά παράθυρα μπορούν να εμφανίζονται ή να κρύβονται· οι τίτλοι και οι προεπισκοπήσεις παραμένουν τοπικά και δεν αποθηκεύονται ούτε ανεβαίνουν

## Γρήγορη εκκίνηση

Windows: κατεβάστε το `WindowPin.exe` ή το πακέτο εγκατάστασης από τα [Releases](https://github.com/ZTOLH/WindowPin/releases) και εκτελέστε.
Linux x86-64 / X11 (απαιτούνται GTK 3.24, XComposite, WM με σύνθεση EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Πατήστε `Esc` δύο φορές εντός 0,6 s για αποκάρφίτσωμα και επιστροφή στην επιλογή· στα Windows κάντε δεξί κλικ στο εικονίδιο της γραμμής εργασιών για έξοδο.

## Απαιτήσεις συστήματος

Windows 10/11 με .NET Framework 4.x· Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH και γραμματοσειρές CJK.

## Σημειώσεις

- Τα εκτελέσιμα και το πακέτο εγκατάστασης των Windows δεν είναι υπογεγραμμένα· ελέγξτε το SHA-256. Δεν προστίθεται καταχώρηση εκκίνησης ή υπηρεσία παρασκηνίου.
- Το Linux υποστηρίζει μόνο συνεδρίες X11· τα εγγενή παράθυρα Wayland δεν ελέγχονται.

## Άδεια και ευχαριστίες

Δείτε τις σημειώσεις του αποθετηρίου· σενάρια δομής και δοκιμές: `build-windows.ps1`, `build-linux.sh`.

---

Για όλες τις λεπτομέρειες, στιγμιότυπα και τεχνικές σημειώσεις, δείτε [Πλήρης τεκμηρίωση στα κινεζικά](README.md)

