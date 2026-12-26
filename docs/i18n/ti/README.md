[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ ኩሉ ግዜ ኣብ ላዕሊ ዘሎ መሳርሒ መስኮት

ኣብ ላዕሊ ንምሕላው መስኮት ብቁጽሪ ወይ ኣርእስቲ ሕረጾም Enter ጸቕጢ። ወሰን ዘይብሉ ምሉእ ማያ ይርከብ፡ ነቲ ሸቶ ድማ ብሓደ ግዜ Esc ብምጽፋፍ ኣብ ውሽጢ 0.6 ሰከንድ ይመልሶ። ንዊንዶውስ ከምኡ'ውን ለይነክስ X11 ተዳልዩ ኣሎ።

## ባህርያት

- ብኢንዴክስ፣ ኣርእስቲ ወይ ስም መተግበሪ ምረጽ። ንምድላይ Ctrl+F፣ ንምሕዳስ F5, ንምምራሕ ↑/↓፣ ናይ ቀጥታ ቅድመ ምርኣይ
- ኣብ ላዕሊ ብምስኣል ወይ ነቲ ናይ ሸቶ ሞኒተር ዝሽፍን ወሰን ዘይብሉ ምሉእ ማያ ገጽ ንምቕያር፤ ዝለዓለ መጠን ኣብ 200 ms ይዕቀብ
- ናይ Windows 2.1 ቅድመ ምርኣይ፡ መሸፈኒ ናብ ታሪ ይውስኽ፣ ካብ ታሪ ዳግም ይምዝገብ፣ ንምንካይን ናብ ታሕቲ ንምልኣኽን
- ናይ ሓጋዚ መስኮት ብመርበብካ ምራኽ ወይ ምስጢር; ኣርእስትታት መስኮትን ቅድመ ምርኣይታትን ኣብ ከባቢኦም ይጸንሑን ፈጺሞም ኣይዕቀቡን ወይ ኣይሰቀልዎን

## ቀልጢፍካ ምጅማር

Windows: `WindowPin.exe` ወይ እቲ ተሃናጺ ካብ [Releases](https://github.com/ZTOLH/WindowPin/releases) ኣውጽእዎ እሞ ስዒቡዎ።
ሊኑክስ x86-64 / X11 (GTK 3.24, XComposite, EWMH WM ትሕዝቶ ኣድላይ እዩ)
```sh
chmod +x ./windowpin && ./windowpin
```
ዲቢያን / ኡቡንቱ: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` ኣብ ውሽጢ 0.6 ሰከንድ ክልተ ግዜ ጸቕጢ ጌርካ ነቲ ፒክተርን ናብ ኣሳታፊ ንምምላስን፤ ኣብ Windows፡ ካብ ትራይ ንምውጻእ ኣብ ምልክት ታሪ ብየማናይ ጠውቑ።

## ብቕዓታት

Windows 10/11 ምስ.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ከምኡ'ውን CJK ቅርጸ-ቐመጦም።

## ትሕዝቶ

- ናይ Windows ባነሪታትን ተሃናጺን ዘይተፈረሙ እዮም፤ SHA-256 ኣረጋግጽ። ዝኾነ ናይ ምጅማር መእተዊ ወይ ናይ ዳሕረ-ገጻ ኣገልግሎት ኣይተወሰኸን።
- ሊኑክስ ን X11 ክፍለ ጊዜታት ጥራይ እዩ ዝድግፍ፤ ናይ ተወላዲ ዊንዶውስ Wayland ክቆጻጸር ኣይክእልን እዩ።

## ፍቃድ & ክሬዲት

ናይ መዝገብ ኣመልካተ-ጽሑፍ; ምህናጽ ስክሪፕታትን ፈተነታትን: `build-windows.ps1`, `build-linux.sh` ርአ።

---

ንዝያዳ ዝርዝር ሓበሬታ፡ ስክሪን ምስረታትን ምሉእ ሰነድን፡ ኣብ [ምሉእ ቀሊል ቻይንኛ README](../../../README.md)

