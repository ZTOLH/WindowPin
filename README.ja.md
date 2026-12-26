[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · **日本語** · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — ウィンドウ常時最前面ツール

番号やタイトルでウィンドウを選び Enter で最前面に固定します。枠なし全画面にも対応し、0.6秒以内に Esc を2回押すと元に戻ります。Windows と Linux X11 版を提供。

## 主な機能

- 番号・タイトル・アプリ名で選択、Ctrl+F 検索、F5 再列挙、↑/↓ 移動、リアルタイムプレビュー
- 最前面固定または対象モニター全体を覆う枠なし全画面、200 ms ごとに最上位を維持
- Windows 2.1 プレビュー: トレイへ隠す、復元、最小化、最背面へ移動に対応
- 補助ウィンドウの表示/非表示切替可能; タイトルとプレビューはローカル専用で保存・送信されない

## クイックスタート

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases)から `WindowPin.exe` またはインストーラーを取得して実行します。
Linux x86-64 / X11（GTK 3.24、XComposite、EWMH 対応 WM が必要）:
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`。
0.6秒以内に `Esc` を2回押すと固定解除して一覧へ戻ります。Windows はトレイアイコンの右クリックから終了。

## 動作環境

Windows 10/11 + .NET Framework 4.x; Linux x86-64、glibc 2.34+、GTK 3.24、X11/XComposite/EWMH、日本語フォント。

## 注意事項

- Windows 版はコード署名されていないため SHA-256 を確認してください。自動起動やバックグラウンドサービスは追加されません。
- Linux は X11 セッションのみ対応し、ネイティブ Wayland ウィンドウは制御できません。

## ライセンス・クレジット

リポジトリ内のライセンス表記を参照; ビルドスクリプト: `build-windows.ps1`, `build-linux.sh`。

---

詳細・スクリーンショット・技術情報は [完全な中国語ドキュメント](README.md)
