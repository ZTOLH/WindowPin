[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · **日本語** · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

詳細・スクリーンショット・技術情報は [完全な中国語ドキュメント](../../../README.md)
