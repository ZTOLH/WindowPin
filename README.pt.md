[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · **Português** · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — manter janela sempre em cima

Escolha uma janela por número ou título e pressione Enter para mantê-la sempre no topo. Inclui tela cheia sem bordas e retorno com dois toques em Esc em 0,6 s. Versões para Windows e Linux X11.

## Recursos principais

- Seleção por índice, título ou app; Ctrl+F busca, F5 atualiza, ↑/↓ navega, prévia ao vivo
- Fixar no topo ou tela cheia sem bordas no monitor da janela; mantido a cada 200 ms
- A prévia do Windows 2.1 adiciona ocultar na bandeja, restaurar, minimizar e enviar para o fundo
- Exibir/ocultar janelas auxiliares; títulos e prévias são usados apenas localmente

## Início rápido

Windows: baixe `WindowPin.exe` ou o instalador em [Releases](https://github.com/ZTOLH/WindowPin/releases) e execute.
Linux x86-64 / X11 (GTK 3.24, XComposite, gerenciador com EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pressione `Esc` duas vezes em 0,6 s para desafixar e voltar à lista; no Windows, saia pelo ícone na bandeja.

## Requisitos

Windows 10/11 com .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e fontes CJK.

## Observações

- Os binários do Windows não são assinados; confira o SHA-256. Não adiciona inicialização automática nem serviço em segundo plano.
- Linux suporta apenas sessões X11; janelas Wayland nativas não podem ser controladas.

## Licença e créditos

Veja os avisos do repositório; scripts de build: `build-windows.ps1`, `build-linux.sh`.

---

Para detalhes completos, capturas de tela e notas técnicas, consulte [Documentação completa em chinês](README.md)
