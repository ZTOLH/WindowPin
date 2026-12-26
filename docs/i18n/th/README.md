[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

ดูรายละเอียด ภาพหน้าจอ และหมายเหตุทางเทคนิคได้ที่ [เอกสารภาษาจีนฉบับเต็ม](../../../README.md)

