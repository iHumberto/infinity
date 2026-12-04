# 🚀 Como instalar e usar o Infinity

> Passo a passo para instalar o plugin Infinity no seu servidor Jellyfin.

## O que é o Infinity

O Infinity é um plugin do Jellyfin que muda o visual da interface: tema escuro roxo, slideshow animado na página inicial e o mesmo estilo no painel de administração. Tudo é configurado pelo painel, e a configuração vale para todos os usuários e aparelhos.

## Antes de começar

- **Jellyfin 12.4** ou mais novo.
- Uma conta de **administrador**.
- O Jellyfin precisa poder gravar na própria pasta web. É o padrão na imagem Docker oficial e nos pacotes Debian/Ubuntu (veja o [FAQ](FAQ.md#o-tema-não-carrega-e-o-log-diz-sem-permissão-para-gravar)).

## Instalação

### Passo 1: Adicione o repositório do Infinity

1. Abra o **Painel** do Jellyfin.
2. Vá em **Plugins** e clique em **Gerenciar Repositórios**.
3. Clique em **+** (adicionar) e preencha:
   - **Nome:** `Infinity`
   - **URL:** `https://github.com/iHumberto/infinity/releases/latest/download/manifest.json`
4. Salve.

### Passo 2: Instale o plugin

1. Volte em **Plugins** e selecione o filtro **Disponível**.
2. Clique em **Infinity** e depois em **Instalar**.
3. Quando o Jellyfin avisar que o plugin será instalado depois de reiniciar, **reinicie o Jellyfin** (Painel > Reiniciar, ou reinicie o container/serviço).

### Passo 3: Confira

1. Recarregue o Jellyfin no navegador (Ctrl+F5 uma vez, para ignorar o cache antigo).
2. O tema escuro roxo e o slideshow aparecem na página inicial.
3. Abra o Painel: a administração também está com o visual novo.
4. Em **Painel > Plugins**, o **Infinity** aparece como *Ativo*.

## O que esperar

- O tema vale em tudo: página inicial, páginas de filmes e séries, player e painel de administração.
- A página inicial mostra um slideshow animado com imagens da sua biblioteca.
- Itens do slideshow e títulos de episódios são clicáveis.
- Nada do Jellyfin é removido. Para voltar ao visual padrão, desligue **Ativar o tema Infinity** na configuração do plugin, ou desinstale o plugin.

## Atualizando

Quando sai uma versão nova, o Jellyfin mostra a atualização em **Painel > Plugins**. Instale e reinicie o Jellyfin. Com a atualização automática de plugins ligada, o Jellyfin faz isso sozinho.

## Desinstalando

1. **Painel > Plugins > Infinity > Desinstalar**.
2. Reinicie o Jellyfin.

A tag `<script>` que o plugin colocou no `index.html` fica lá até os arquivos web do Jellyfin serem substituídos (por exemplo, na próxima atualização do Jellyfin ou ao recriar o container). Sem o plugin ela não faz nada: o navegador recebe um 404 e carrega a interface padrão.

## Precisa de ajuda?

Veja o [FAQ](FAQ.md) para dúvidas comuns, ou o [Guia de personalização](CUSTOMIZATION.md) para ajustar o tema.
