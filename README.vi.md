[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · **Tiếng Việt** · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Công cụ giữ cửa sổ luôn ở trên cùng

Chọn cửa sổ theo số hoặc tiêu đề rồi nhấn Enter để giữ luôn ở trên cùng. Có chế độ toàn màn hình không viền và nhấn Esc hai lần trong 0,6 s để quay về cửa sổ ban đầu. Dùng cho Windows và Linux X11.

## Tính năng chính

- Chọn theo chỉ số, tiêu đề hoặc tên ứng dụng; Ctrl+F tìm, F5 làm mới, ↑/↓ di chuyển, xem trước trực tiếp
- Ghim ở trên hoặc chuyển toàn màn hình không viền phủ màn hình đích; duy trì topmost mỗi 200 ms
- Bản xem trước Windows 2.1 thêm ẩn vào khay, khôi phục từ khay, thu nhỏ và đẩy xuống dưới cùng
- Tùy chọn hiện/ẩn cửa sổ phụ; tiêu đề và bản xem trước chỉ lưu cục bộ, không bao giờ lưu lại hay tải lên

## Bắt đầu nhanh

Windows: tải `WindowPin.exe` hoặc trình cài đặt từ [Releases](https://github.com/ZTOLH/WindowPin/releases) và chạy.
Linux x86-64 / X11 (cần GTK 3.24, XComposite, trình quản lý cửa sổ hỗ trợ EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Nhấn `Esc` hai lần trong 0,6 s để bỏ ghim và về trình chọn; trên Windows nhấp chuột phải biểu tượng khay để thoát.

## Yêu cầu hệ thống

Windows 10/11 với .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH và phông CJK.

## Lưu ý

- Tệp thực thi và trình cài đặt Windows chưa ký số; hãy xác minh SHA-256. Không thêm mục khởi động hay dịch vụ nền.
- Linux chỉ hỗ trợ phiên X11; không điều khiển được cửa sổ Wayland gốc.

---

Để xem chi tiết, ảnh chụp màn hình và ghi chú kỹ thuật, hãy xem [Tài liệu đầy đủ bằng tiếng Trung](README.md)

