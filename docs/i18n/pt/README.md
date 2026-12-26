[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · **Português** · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

Para detalhes completos, capturas de tela e notas técnicas, consulte [Documentação completa em chinês](../../../README.md)
