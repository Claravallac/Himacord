<div align="center">
  <img src="src/Brisa/Assets/Brisa.png" width="112" alt="Ícone do Himacord: um gatinho branco em fundo roxo">

  <h1>Himacord</h1>

  <p><strong>Um túnel só para o Discord. O resto do PC continua na conexão normal.</strong></p>

  <p>
    <img src="https://img.shields.io/badge/plataforma-Windows%20x64-6C4BD8?style=flat-square" alt="plataforma: Windows x64">
    <img src="https://img.shields.io/badge/feito%20com-.NET%2010-6C4BD8?style=flat-square" alt="feito com .NET 10">
    <a href="LICENSE"><img src="https://img.shields.io/badge/licen%C3%A7a-GPL--3.0-6C4BD8?style=flat-square" alt="licença GPL-3.0"></a>
  </p>

  [Sobre](#sobre) · [Recursos](#recursos) · [Instalar](#instalar) · [Como usar](#como-usar) · [Requisitos](#requisitos) · [Créditos](#créditos) · [English](README.en.md)
</div>

## Sobre

O Himacord é um fork do [Brisa VPN](https://github.com/insxnsive/brisa) com visual próprio. Ele usa WireGuard, através do WireSock, para colocar apenas o Discord no túnel.

> O app se chama Himacord na tela. Arquivos internos, como `Brisa.exe` e a pasta de dados, mantêm o nome original.

O que muda em relação ao original (dezembro de 2026):

- Ícone novo: um gatinho branco espiando em fundo roxo.
- Barra de título própria, com botões de minimizar e fechar no estilo do app.
- Tema roxo e nome Himacord.

## Recursos

- Só o Discord entra no túnel. Navegador e jogos seguem pela rota normal.
- Entre com a sua conta Proton ou importe um arquivo `.conf` do WireGuard.
- Fechar a janela mantém o app e a conexão na bandeja.
- Interface em português e em inglês.

## Instalar

O Himacord ainda não publica Releases próprias. Para gerar o instalador:

1. Abra a aba [Actions](https://github.com/Claravallac/Himacord/actions) e rode o workflow **Windows build and release**.
2. Quando terminar, baixe o artefato **Brisa-win-x64** e extraia o ZIP.
3. Rode o `Brisa-win-Setup.exe`.

Para compilar no seu PC, veja [como compilar](docs/development.md) e use o endereço deste repositório no `git clone`.

O instalador não tem assinatura digital, então o SmartScreen pode avisar sobre editor desconhecido. O arquivo `SHA256SUMS` que acompanha o build permite conferir o SHA-256 de cada download.

> **Atenção:** a atualização automática ainda aponta para o Brisa original. Quando sair uma versão mais nova lá, ela pode substituir o Himacord instalado.

## Como usar

1. Abra o app pelo menu Iniciar.
2. Entre na conta Proton, ou importe o seu perfil em Configurações → Avançado.
3. Escolha a rota, se quiser, e clique em **Conectar**.

Conectar e desconectar fecham e reabrem o Discord. Saia de qualquer chamada antes.

## Requisitos

- Windows x64, de preferência o Windows 11.
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0). O instalador baixa se faltar; na versão portátil, instale antes.
- Permissão de administrador para conectar ou desconectar.
- [WireSock Secure Connect SDK](https://wiresock.net/wiresock-sdk), baixado na primeira conexão se faltar.
- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) para a verificação da Proton.
- Uma conta Proton ou o seu próprio `.conf`.
- Nenhum outro túnel do WireSock ou do GoLiveBypass ativo.

## Créditos

O Himacord só existe por causa do trabalho de quem criou os projetos originais:

- [**Brisa VPN**](https://github.com/insxnsive/brisa), de **insxnsive**: o app nativo para Windows em que o Himacord se baseia.
- [**GoLiveBypass**](https://github.com/bezumiya/GoLiveBypass), de **bezumiya** e colaboradores: o projeto do qual o Brisa nasceu.
- [**protonvpn-wg-confgen**](https://github.com/hatemosphere/protonvpn-wg-confgen), de **hatemosphere**: a base da ferramenta que gera os perfis da Proton.

As licenças de tudo que vem dentro estão em [avisos de terceiros](THIRD-PARTY-NOTICES.md).

## Licença

[GPL-3.0-or-later](LICENSE), sem garantia. Os avisos de direitos autorais originais foram mantidos.

O Himacord não tem vínculo com Discord, Proton ou WireSock. Não use o app para burlar moderação ou contornar restrições legais e de plataforma.
