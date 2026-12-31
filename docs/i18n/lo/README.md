[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ ເຄື່ອງມືປ່ອງຢ້ຽມຢູ່ເທິງສຸດສະເຫມີ

ເລືອກປ່ອງຢ້ຽມໂດຍເລກຫລືຫົວຂໍ້ແລະກົດ Enter ເພື່ອຮັກສາມັນຢູ່ເທິງສຸດ. ລວມທັງ ຫນ້າ ຈໍເຕັມທີ່ບໍ່ມີຂອບແລະຟື້ນຟູເປົ້າ ຫມາຍ ດ້ວຍການກົດ Esc ສອງຄັ້ງພາຍໃນ 0.6 ວິນາທີ. ມີ ສໍາ ລັບ Windows ແລະ Linux X11.

## ຄຸນລັກສະນະ

- ເລືອກໂດຍດັດຊະນີ, ຫົວຂໍ້ຫຼືຊື່ແອັບ; Ctrl + F ເພື່ອຄົ້ນຫາ, F5 ເພື່ອປັບປຸງ, ↑ / ↓ ເພື່ອ ນໍາ ທາງ, ການເບິ່ງເບື້ອງຕົ້ນສົດ
- ປິນຢູ່ເທິງສຸດຫຼືປ່ຽນໄປເປັນ ຫນ້າ ຈໍເຕັມທີ່ບໍ່ມີຂອບປົກຄຸມຈໍຕິດຕາມເປົ້າ ຫມາຍ; topmost ຮັກສາທຸກໆ 200 ms
- Windows 2.1 preview ເພີ່ມ hide-to-tray, restore from tray, minimize ແລະ send-to-bottom
- ຕົວເລືອກສະແດງ ຫຼື ເຊື່ອງປ່ອງຢ້ຽມຊ່ວຍ; ຫົວຂໍ້ປ່ອງຢຽບ ແລະ ການເບິ່ງລ່ວງຫນ້າຢູ່ທ້ອງຖິ່ນແລະບໍ່ເຄີຍຖືກເກັບໄວ້ຫຼືອັບໂຫລດ

## ເລີ່ມຕົ້ນໄວ

Windows: ດາວໂຫລດ `WindowPin.exe` ຫຼືເຄື່ອງຕິດຕັ້ງຈາກ [Releases] (((https://github.com/ZTOLH/WindowPin/releases) ແລະແລ່ນມັນ.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH ທີ່ຕ້ອງໃຊ້ WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
ກົດ `Esc` ສອງຄັ້ງພາຍໃນ 0.6 ວິນາທີເພື່ອປົດ pin ແລະກັບໄປຫາເຄື່ອງເລືອກ; ໃນ Windows, ໃຫ້ຄລິກຂວາໃສ່ໄອຄອນ tray ເພື່ອອອກຈາກ.

## ຄວາມຕ້ອງການ

Windows 10/11 ກັບ.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ແລະ CJK fonts.

## ບັນທຶກ

- Windows binaries ແລະ installer ແມ່ນ unsigned; ກວດສອບ SHA-256. ບໍ່ມີການເຂົ້າລະບົບເລີ່ມຕົ້ນ ຫຼື ການບໍລິການພື້ນຫລັງຖືກເພີ່ມ.
- Linux ສະ ຫນັບ ສະ ຫນູນ ຊຸດ X11 ເທົ່ານັ້ນ; ປ່ອງຢ້ຽມ Wayland ພື້ນເມືອງບໍ່ສາມາດຄວບຄຸມໄດ້.

## ໃບອະນຸຍາດ & ກູ້ຢືມ

ເບິ່ງແຈ້ງການຂອງບ່ອນເກັບຂໍ້ມູນ; ສ້າງສະຄິບແລະທົດສອບ: `build-windows.ps1`, `build-linux.sh`.

---

ສໍາລັບລາຍລະອຽດເພີ່ມເຕີມ, ຮູບພາບຈໍແລະເອກະສານທີ່ເຕັມໄປດ້ວຍ, ເບິ່ງ [README ຈີນທີ່ງ່າຍດາຍເຕັມ](../../../README.md)

