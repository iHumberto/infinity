🇺🇸 [Read in English](README.md)

<div align="center">

![Project Stage][Static-Badge]
![Maintenance][maintenance-shield]
![License][license-shield]
<a href="https://forgejo.humbertof.dev/Humberto/infinity/">![Repository][repo-shield]</a>
![Tests][tests-shield]
</div>

# Infinity

Tema customizado para Jellyfin, baseado no [Finity](https://github.com/prism2001/finity) por prism2001, distribuído como **plugin do Jellyfin**: instale pelo catálogo de plugins, configure pelo painel, e ele continua funcionando depois das atualizações do Jellyfin.

## O que muda em relação ao Finity

### 🎨 Tema de cores — Dark Purple

Palheta inteira refeita com roxo `#9400D3` como cor primária:

- Fundo da página com undertone roxo (`#9400D3`)
- Cards, header, sidebar e botões com tons de roxo escuro
- Barra de progresso, hover de listas e scrollbar em roxo
- Borda de seleção (multi-select) em roxo
- Checkbox de seleção com fundo roxo e checkmark branco
- Hover de botões com roxo transparente (não mais preto sólido)
- Botão Play com fade roxo no hover
- Gradiente do backdrop do slideshow em tons roxos

### 🖱️ Feedback visual de hover e foco

- Borda roxa ao redor do card no hover do mouse
- Borda roxa ao navegar com controle remoto/teclado (`.focused`)
- List items ganham outline roxo sutil + fundo no hover

### 📐 Layout e páginas de detalhes

- Backdrop ocupa 100% da largura (`--detail-page-backdrop-width: 100vw`, offset 0)
- Máscara lateral com gradiente escuro sólido (sem blur) para legibilidade do texto
- Máscara cobre a área de texto (60vw)
- Temporadas em slider horizontal ocupando 94% da tela
- Episódios em grid com 94% de largura, navegável por setas e touch
- Fonte alterada para **Kodchasan** (configurável)

### 🎬 Slideshow

- 16 itens (original: 8)
- Slides clicáveis — direcionam para a página do item
- Títulos de episódios clicáveis no grid view
- Intervalo sincronizado com a animação Ken Burns (10s)
- `will-change` em elementos animados para GPU acceleration
- Correção dos dots indicadores de posição
- Correção na inicialização do cronômetro

### 🖥️ Dashboard e páginas de admin

O tema também estiliza a Dashboard de administração, que o campo de CSS customizado do Branding não alcança:

- Fundo roxo escuro em todas as páginas de admin
- **Painel lateral (sidebar)**: fundo roxo opaco (`#0D0A14`), itens de navegação com formato pill, texto branco, hover roxo com texto preservado, espaçamento entre seções
- **Cards e painéis**: bordas arredondadas (15px), fundo escuro (`#15121A`), consistente com os cards da Home
- **Tipografia**: fonte Kodchasan em todos os componentes MUI (Typography, Button, Input, ListItem, Tab, Chip, Select, etc.)
- **Formulários**: inputs, selects, textareas com fundo escuro e foco roxo
- **Botões**: formato pill em todos os botões (padrão, submit, warning, outlined, text)
- **Páginas de plugins, metadata manager e configuração** com o mesmo tema visual

## Instalação

O Infinity é um plugin comum do Jellyfin. Precisa do **Jellyfin 12.4** ou mais novo.

### 1. Adicione o repositório

1. Abra **Painel > Plugins** e clique em **Gerenciar Repositórios**.
2. Adicione um repositório novo:
   - **Nome:** `Infinity`
   - **URL:** `https://github.com/iHumberto/infinity/releases/latest/download/manifest.json`
3. Salve.

### 2. Instale o plugin

1. De volta em **Painel > Plugins**, use o filtro **Disponível** e encontre o **Infinity**.
2. Clique nele e escolha **Instalar**.
3. **Reinicie o Jellyfin** (Painel > Reiniciar, ou reinicie o container/serviço).
4. Recarregue a página no navegador. O tema, o slideshow e o visual do painel entram sozinhos.

Pronto: sem editar `index.html`, sem CSS customizado, sem CDN.

### Instalação manual

Baixe o `infinity_X.Y.Z.zip` do [último release](https://github.com/iHumberto/infinity/releases/latest), extraia numa pasta chamada `Infinity_X.Y.Z.0` dentro do diretório `plugins` do Jellyfin (no Docker: `/config/plugins/`) e reinicie o Jellyfin.

### Como funciona

A cada inicialização, o plugin insere **uma** tag `<script>` no `index.html` do Jellyfin, entre os marcadores `<!-- infinity:begin -->` e `<!-- infinity:end -->`. Esse script lê a configuração do servidor e carrega os arquivos do tema, que vêm embutidos no plugin e são servidos em `/Infinity/Web/`. Como isso acontece em toda inicialização, o tema sobrevive às atualizações do Jellyfin que trazem um `index.html` novo.

> **Permissões:** o Jellyfin precisa poder gravar na própria pasta web (`/jellyfin/jellyfin-web` na imagem Docker oficial). É o padrão na imagem oficial e nos pacotes Debian/Ubuntu. Se o log mostrar `Infinity: sem permissão para gravar`, dê ao usuário do Jellyfin permissão de escrita no `index.html`.

### Atualizando da 2.x (método via CDN)

Antes de instalar o plugin, remova a instalação antiga, senão o tema carrega duas vezes:

1. Tire as linhas do Infinity do `index.html` (ou remova a montagem do `index.html` customizado no `docker-compose.yaml`).
2. Em **Painel > Geral > Marca > CSS personalizado**, apague a linha `@import` e, se existir, o bloco que começa com `/* ══ INFINITY-CONFIG ══ */` (salvo pela página de configuração antiga; as cores com `!important` dele passariam por cima da configuração do plugin).
3. Opcional: a página de configuração antiga guardava as opções no `localStorage` de cada navegador; o plugin ignora isso e usa a configuração do servidor.

## ⚙️ Configuração

Vá em **Painel > Plugins > Infinity** (também no menu lateral do painel). A configuração fica no servidor e vale para **todos os usuários e aparelhos**:

- **Geral** — liga e desliga o tema, o tema do painel, o slideshow e os títulos de episódio clicáveis
- **Cores** — 10 cores com seletor e prévia ao vivo (hex, rgb, rgba)
- **Fonte** — qualquer família de fonte, mais uma URL de folha de estilo opcional (ex.: Google Fonts)
- **Slideshow** — origem (adicionados recentemente, aleatório ou lista manual de IDs), quantidade, intervalo, transição, animação Ken Burns, título e logo

👉 [Guia completo de configuração](docs/pt-BR/CUSTOMIZATION.md)

## Screenshots

<div align="center">

<img src="screenshots/Screenshot_01.png" title="Home - slideshow 01" width="75%"/>
<img src="screenshots/Screenshot_02.png" title="Home - slideshow 02" width="75%"/></br>
<img src="screenshots/Screenshot_03.png" title="Home - Continue Watching, Next, Recent Movies" width="75%"/>
<img src="screenshots/Screenshot_10.png" title="Home - New colors selection mode" width="75%"/>
<img src="screenshots/Screenshot_04.png" title="Movie page" width="75%"/></br>
<img src="screenshots/Screenshot_05.png" title="New series page, with slide seasons" width="75%"/>
<img src="screenshots/Screenshot_08.png" title="New series page, with bigger grid episodes" width="75%"/>
<img src="screenshots/Screenshot_09.png" title="New Admin dashboard" width="75%"/>
</div>

## 📚 Documentação

- [Guia de uso](docs/pt-BR/USAGE.md) — instalação e primeiros passos
- [Guia de personalização](docs/pt-BR/CUSTOMIZATION.md) — cores, fonte e slideshow
- [FAQ](docs/pt-BR/FAQ.md) — perguntas frequentes
- [Changelog](CHANGELOG.md)

## Compilando a partir do código

```bash
npm run build                      # recria js/slideshowpure.js a partir de js/modules/
node test/run-tests.js             # testes do tema
dotnet build plugin/Jellyfin.Plugin.Infinity -c Release   # DLL do plugin (SDK .NET 10)
```

O plugin embute o `css/` e o `js/` deste repositório na compilação, então os arquivos do tema são a única fonte da verdade.

## Licença

Este projeto é licenciado sob a [GNU GPL v3](LICENSE).

[maintenance-shield]: https://img.shields.io/maintenance/yes/2026.svg
[Static-Badge]: https://img.shields.io/badge/production-Ready-brightgreen?logo=Forgejo
[repo-shield]: https://img.shields.io/badge/forgejo-repo-brightgreen?logo=forgejo
[license-shield]: https://img.shields.io/badge/License-GNU_GPL_v3-brightgreen?style=flat&logo=gnuprivacyguard
[tests-shield]: https://github.com/iHumberto/infinity/actions/workflows/test.yml/badge.svg
