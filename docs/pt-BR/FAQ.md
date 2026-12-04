# ❓ Perguntas frequentes

> Dúvidas comuns sobre o plugin Infinity para Jellyfin.

## Instalação

### O Infinity não aparece no catálogo de plugins.

Confira a URL do repositório em **Painel > Plugins > Gerenciar Repositórios**. Ela precisa ser exatamente:

```
https://github.com/iHumberto/infinity/releases/latest/download/manifest.json
```

O Infinity exige o Jellyfin **12.4** ou mais novo; versões antigas não o listam.

### Instalei o plugin, mas o tema não aparece.

1. Você **reiniciou o Jellyfin** depois de instalar? Plugins só carregam na inicialização.
2. Recarregue a página ignorando o cache (Ctrl+F5 ou Cmd+Shift+R).
3. Confira se **Ativar o tema Infinity** está ligado em **Painel > Plugins > Infinity**.
4. Procure no log do Jellyfin as linhas que começam com `Infinity:`.

### O tema não carrega e o log diz "sem permissão para gravar".

O plugin precisa gravar uma linha no `index.html` do Jellyfin, e o usuário do Jellyfin não consegue escrever na pasta web. Dê permissão de escrita no `index.html` da pasta web:

| Instalação | Pasta web |
|---|---|
| Docker (jellyfin/jellyfin) | `/jellyfin/jellyfin-web/` |
| Docker (linuxserver/jellyfin) | `/usr/share/jellyfin/web/` |
| Pacotes Linux | `/usr/share/jellyfin/web/` |
| Windows | `C:\Program Files\Jellyfin\Server\jellyfin-web\` |

Se você monta um `index.html` customizado no Docker, remova essa montagem: o plugin substitui ela.

### O tema carrega duas vezes, ou fica estranho depois de atualizar da 2.x.

A instalação antiga ainda está ativa. Tire as linhas do Infinity do `index.html` (ou a montagem do `index.html` customizado) e, em **Painel > Geral > Marca > CSS personalizado**, a linha `@import` e qualquer bloco `/* ══ INFINITY-CONFIG ══ */`. Veja [Atualizando da 2.x](../../README.pt-BR.md#atualizando-da-2x-método-via-cdn).

### Ainda preciso editar o `index.html` ou o CSS personalizado?

Não. O plugin faz as duas coisas. Deixe o campo de CSS personalizado livre para os seus próprios ajustes.

### O Infinity baixa algo da internet?

Os arquivos do tema vêm embutidos no plugin e são servidos pelo seu próprio Jellyfin. Só a fonte padrão (Kodchasan) vem do Google Fonts, além de qualquer URL de fonte que você configurar.

## Configuração

### A configuração é por usuário?

Não. Ela fica no servidor e vale para todo mundo, em qualquer navegador e aparelho.

### Mudei uma opção, mas os outros não veem.

As mudanças valem no próximo carregamento da página. Peça para recarregarem o Jellyfin.

### Por que as cores não mudaram?

Confira se você clicou em **Salvar**. A prévia ao vivo só mostra o resultado na página de configuração; a mudança só é gravada depois de salvar.

Se você usou o Infinity 2.x, confira também se o CSS personalizado do Branding ainda tem um bloco `/* ══ INFINITY-CONFIG ══ */`: as cores dele vencem a configuração do plugin.

### Ainda posso usar o CSS personalizado do Branding?

Sim. O seu CSS personalizado carrega junto com o Infinity, então serve para pequenos ajustes. A configuração do plugin é o jeito recomendado de mudar cores e fonte.

## Slideshow

### O slideshow mostra poucos itens ou nenhum.

Confira a origem na página de configuração:
- **Adicionados recentemente**: só itens recentes. Se nada foi adicionado há um tempo, pode mostrar poucos.
- **Aleatório**: precisa de filmes ou séries nas bibliotecas.
- **Lista manual**: confira os IDs. IDs inválidos são ignorados.

### O slideshow aparece um instante depois da página.

É esperado: ele busca os itens no servidor depois que a home aparece, geralmente em cerca de um segundo.

### Dá para desligar o slideshow?

Sim. Desligue **Slideshow na página inicial** na seção **Geral** e salve. O resto do tema continua funcionando.

## Atualizações

### Como atualizo?

O Jellyfin mostra as versões novas em **Painel > Plugins**. Instale a atualização e reinicie o Jellyfin. Com a atualização automática de plugins ligada, o Jellyfin faz isso sozinho.

### O tema sobrevive às atualizações do Jellyfin?

Sim. O plugin coloca a tag de volta no `index.html` em toda inicialização, então uma atualização do Jellyfin que traz um `index.html` novo é resolvida sozinha.

## Problemas

### O painel de administração está sem o tema.

Confira se **Tema no painel de administração** está ligado na seção **Geral**.

### Aparece um erro de Content Security Policy (CSP).

Se o seu proxy reverso envia cabeçalhos CSP, libere `https://fonts.googleapis.com` e `https://fonts.gstatic.com` (Kodchasan e Google Fonts), além do host de qualquer URL de fonte que você configurar. Os arquivos do tema vêm do seu próprio servidor.
