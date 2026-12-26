[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · **ไทย** · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — เครื่องมือตรึงหน้าต่างให้อยู่บนสุดเสมอ

เลือกหน้าต่างด้วยหมายเลขหรือชื่อเรื่อง แล้วกด Enter เพื่อให้อยู่บนสุดเสมอ มีโหมดเต็มจอไร้ขอบ และกด Esc สองครั้งภายใน 0.6 s เพื่อกลับไปหน้าต่างเดิม ใช้ได้ทั้ง Windows และ Linux X11

## ฟีเจอร์หลัก

- เลือกด้วยลำดับ ชื่อเรื่อง หรือชื่อแอป; Ctrl+F ค้นหา, F5 รีเฟรช, ↑/↓ เลื่อน, พรีวิวสด
- ตรึงไว้บนสุดหรือเต็มจอไร้ขอบครอบจอเป้าหมาย คงสถานะ topmost ทุก 200 ms
- รุ่นพรีวิว Windows 2.1 เพิ่มซ่อนลง tray, คืนจาก tray, ย่อ และส่งไปล่างสุด
- เลือกแสดง/ซ่อนหน้าต่างเสริม ชื่อเรื่องและพรีวิวอยู่ในเครื่องเท่านั้น ไม่เคยบันทึกหรืออัปโหลด

## เริ่มต้นอย่างรวดเร็ว

Windows: ดาวน์โหลด `WindowPin.exe` หรือตัวติดตั้งจาก [Releases](https://github.com/ZTOLH/WindowPin/releases) แล้วรัน
Linux x86-64 / X11 (ต้องการ GTK 3.24, XComposite, WM ที่รองรับ EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`
กด `Esc` สองครั้งภายใน 0.6 s เพื่อเลิกตรึงและกลับไปหน้าเลือก บน Windows คลิกขวาไอคอน tray เพื่อออก

## ความต้องการของระบบ

Windows 10/11 พร้อม .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH และฟอนต์ CJK

## ข้อควรระวัง

- ไบนารีและตัวติดตั้ง Windows ไม่ได้ลงนาม กรุณาตรวจ SHA-256 ไม่เพิ่มรายการเริ่มต้นหรือบริการพื้นหลัง
- Linux รองรับเฉพาะเซสชัน X11 ไม่สามารถควบคุมหน้าต่าง Wayland แบบเนทีฟได้

---

ดูรายละเอียด ภาพหน้าจอ และหมายเหตุทางเทคนิคได้ที่ [เอกสารภาษาจีนฉบับเต็ม](README.md)

