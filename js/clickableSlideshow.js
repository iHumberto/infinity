/**
 * Finity - Slideshow clicável
 *
 * Ao clicar no slide ativo (na imagem/backdrop), navega para a
 * página de detalhes do item exibido no momento.
 *
 * Cliques nos botões internos (Play, Detalhes, Favorito, Dots,
 * setas e pause) são ignorados — eles continuam funcionando
 * normalmente com seus próprios handlers.
 */
(function () {
  'use strict';

  const DEBUG = window.DEBUG_INFINITY === true;
  const debugLog = DEBUG ? console.log.bind(console) : () => {};

  // Seletores de elementos que NÃO devem disparar a navegação
  const IGNORE_SELECTORS = [
    '.play-button',
    '.detail-button',
    '.favorite-button',
    '.left-arrow',
    '.right-arrow',
    '.dot',
    '#slideshow-pause-button',
    '.button-container',
    '.dots-container',
  ].join(', ');

  /**
   * Retorna o item ID do slide ativo.
   * O script do slideshow armazena o ID no atributo data-item-id do .slide.
   */
  function getActiveItemId() {
    const activeSlide = document.querySelector('.slide.active');
    if (!activeSlide) return null;
    return activeSlide.dataset.itemId || activeSlide.dataset.id || null;
  }

  /**
   * Navega para a página de detalhes do item.
   * Usa o router interno do Jellyfin quando disponível,
   * com fallback para hash navigation.
   */
  function navigateToItem(itemId) {
    if (!itemId) {
      console.warn('[clickableSlideshow] Item ID não encontrado no slide ativo.');
      return;
    }

    console.log('[clickableSlideshow] Navegando para item:', itemId);

    // Tenta usar o ApiClient para descobrir o tipo do item e navegar corretamente
    try {
      const apiClient = window.ApiClient;
      if (apiClient) {
        apiClient.getItem(apiClient.getCurrentUserId(), itemId).then(function (item) {
          if (window.Emby && window.Emby.Page) {
            window.Emby.Page.show('/details?id=' + itemId);
          } else {
            window.location.hash = '/details?id=' + itemId;
          }
        }).catch(function () {
          window.location.hash = '/details?id=' + itemId;
        });
        return;
      }
    } catch (e) {
      // ApiClient não disponível, usa fallback
    }

    // Fallback direto
    window.location.hash = '/details?id=' + itemId;
  }

  /**
   * Um único listener no document (event delegation).
   *
   * Antes o listener ia no #slides-container encontrado na primeira vez e o
   * observer era desligado. Só que o slideshow recria o container (volta para a
   * home, container órfão removido e reinserido na #homeTab, re-init do
   * observer), e o container novo ficava sem clique. No document, vale para
   * qualquer container, presente ou futuro.
   */
  function onClick(event) {
    const target = event.target;
    if (!target || typeof target.closest !== 'function') return;
    if (!target.closest('#slides-container')) return;

    // Ignora cliques em botões e controles internos
    if (target.closest(IGNORE_SELECTORS)) return;

    // Só age se o clique foi dentro de um .slide.active
    const activeSlide = target.closest('.slide.active');
    if (!activeSlide) return;

    event.preventDefault();
    navigateToItem(activeSlide.dataset.itemId || activeSlide.dataset.id || getActiveItemId());
  }

  // Guarda contra carga dupla do script (o loader do plugin e o index.html antigo)
  if (!window.__infinityClickableSlideshow) {
    window.__infinityClickableSlideshow = true;
    document.addEventListener('click', onClick);
    debugLog('[clickableSlideshow] Listener de clique registrado no document.');
  }

})();
