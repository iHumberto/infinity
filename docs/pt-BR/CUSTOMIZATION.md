# 🎨 Personalizando o tema Infinity

> Mude cores, fonte e slideshow pelo painel, sem editar nenhum arquivo.

## O que é

A página de configuração do Infinity permite ao administrador do servidor personalizar o tema pelo painel. A configuração fica **no servidor**, então vale para todos os usuários, navegadores e aparelhos.

## Abrindo a página de configuração

1. Entre como **administrador**.
2. Abra o **Painel**.
3. Clique em **Infinity** no menu lateral, ou vá em **Plugins > Infinity**.

A página tem cinco seções: **Geral**, **Cores**, **Fonte**, **Slideshow** e **Sobre**. Clique em **Salvar** para aplicar; quem já está com o Jellyfin aberto vê a mudança ao recarregar a página.

## Geral

| Opção | O que faz |
|---|---|
| Ativar o tema Infinity | Desligado, o Jellyfin volta ao visual padrão (o plugin continua instalado) |
| Tema no painel de administração | Aplica as cores do Infinity ao painel, à configuração e à página de plugins |
| Slideshow na página inicial | Destaques em tela cheia no topo da home |
| Títulos de episódios clicáveis | Na grade de episódios, o título abre a página do episódio |

## Cores

Dez cores que você pode mudar:

| Cor | O que afeta |
|---|---|
| Fundo | Fundo geral |
| Texto | Texto principal da interface |
| Destaque | Links, botões, seleções, barras de progresso, chaves, barra de rolagem |
| Fundo dos cards | Fundo dos blocos de conteúdo |
| Cabeçalho | Barra do topo |
| Barra lateral | Menu da esquerda |
| Botões | Fundo dos botões |
| Aviso | Alertas e ações perigosas |
| Borda de seleção | Contorno de itens selecionados ou em foco, checkboxes |
| Campos de texto | Fundo dos campos de digitação |

Para mudar uma cor, clique no **quadrado colorido** para abrir o seletor, ou digite no campo de texto. Formatos aceitos: `#RGB`, `#RRGGBB`, `#RRGGBBAA`, `rgb()` e `rgba()`. Um valor inválido ganha contorno vermelho e não é salvo.

A página mostra uma **prévia ao vivo** enquanto você edita, para testar as cores antes de salvar. Os tons mais claros e transparentes do destaque (hover, itens selecionados, barras de progresso) são calculados a partir da cor escolhida.

## Fonte

1. **Família da fonte:** o nome da fonte, por exemplo `Inter` ou `Poppins`.
2. **URL da folha de fonte (opcional):** um link `https://` para uma folha de estilo que define a fonte, por exemplo `https://fonts.googleapis.com/css2?family=Inter:wght@400;600&display=swap`.

Deixe a URL vazia para usar uma fonte que já esteja disponível, ou a padrão **Kodchasan**.

> 💡 No Google Fonts, escolha a fonte, clique em **Get embed code** e copie só a URL dentro de `href="..."`.

## Slideshow

| Opção | O que faz | Mín. | Máx. |
|---|---|---|---|
| Quantidade de itens | Quantos itens giram no slideshow | 1 | 100 |
| Intervalo (segundos) | Tempo entre um slide e outro | 1 | 300 |
| Transição (ms) | Tempo do esmaecimento entre slides | 0 | 10.000 |
| Ken Burns (segundos) | Duração do zoom lento no fundo | 1 | 60 |

E três opções de ligar/desligar:
- **Animação Ken Burns** — zoom lento na imagem de fundo.
- **Mostrar o título em texto** — mostra o nome do item.
- **Esconder o logo do título** — esconde a imagem do logo do item.

### Origem dos itens

- **Adicionados recentemente** — padrão. Os filmes e séries mais novos.
- **Aleatório** — filmes e séries aleatórios da biblioteca.
- **Lista manual de IDs** — você escolhe exatamente o que aparece. Surge uma caixa de texto: um ID por linha, ou separados por vírgula. IDs inválidos são ignorados.

> 💡 **Como achar o ID de um item:** abra a página do filme ou da série. O ID está na barra de endereço, depois de `id=`: `.../details?id=a1b2c3d4...`.

## Salvar e restaurar

- **Salvar** — grava a configuração no servidor. Ela sobrevive a reinícios e atualizações do Jellyfin.
- **Restaurar padrões** — preenche o formulário com os valores originais do Infinity. Clique em **Salvar** depois para aplicar.
