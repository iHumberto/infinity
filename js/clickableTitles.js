/**
 * Jellyfin - Make episode titles in grid view clickable.
 *
 * One click listener on the document (event delegation, capture phase),
 * limited to the episode list containers.
 *
 * It used to attach the listener to the first container found and then
 * disconnect its MutationObserver. Jellyfin is a single-page app: opening
 * another series or season renders a new container, which never got the
 * listener, so titles stopped being clickable until the page was reloaded.
 * On the document, every container, present or future, is covered.
 */
(function() {
    'use strict';

    const DEBUG = window.DEBUG_INFINITY === true;
    const debugLog = DEBUG ? console.log.bind(console) : () => {};

    // Episode list containers where titles become clickable
    const containerSelector = '#childrenContent .itemsContainer.vertical-list, #content .itemsContainer.vertical-list';
    const titleSelector = '.listItemBody > .listItemBodyText:first-child';

    function onClick(event) {
        const target = event.target;
        if (!target || typeof target.closest !== 'function') return;
        if (!target.closest(containerSelector)) return;

        const titleElement = target.closest(titleSelector);
        if (!titleElement) return;

        const listItem = titleElement.closest('.listItem.listItem-largeImage');
        if (!listItem) {
            console.warn('Jellyfin Custom Script: Could not find parent list item for title.');
            return;
        }
        const imageLink = listItem.querySelector('.listItemImage[data-action="link"]');
        if (!imageLink) {
            console.warn('Jellyfin Custom Script: Could not find clickable image link for title.');
            return;
        }
        debugLog('Jellyfin Custom Script: Title clicked, triggering image link click for item ID:', listItem.dataset.id);
        event.preventDefault();
        event.stopPropagation();
        // The synthetic click targets the image, not a title, so it is not caught again.
        imageLink.click();
    }

    // Guard against the script being loaded twice (plugin loader and old index.html)
    if (!window.__infinityClickableTitles) {
        window.__infinityClickableTitles = true;
        document.addEventListener('click', onClick, true); // capture: runs before Jellyfin's handlers
        debugLog('Jellyfin Custom Script: Title click listener registered on the document.');
    }

})();
