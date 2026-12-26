[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

Để xem chi tiết, ảnh chụp màn hình và ghi chú kỹ thuật, hãy xem [Tài liệu đầy đủ bằng tiếng Trung](../../../README.md)

