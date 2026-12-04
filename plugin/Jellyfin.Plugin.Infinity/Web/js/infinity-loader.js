/*
 * Infinity loader — injetado pelo plugin no index.html do jellyfin-web.
 * Lê a configuração do servidor (/Infinity/Config) e carrega o tema e o slideshow,
 * todos servidos pelo próprio plugin (/Infinity/Web/...). Sem CDN e sem index.html fixo.
 * Licença: GPLv3 (jellyfin-plugin-infinity)
 */
(function () {
    'use strict';

    if (window.__INFINITY_LOADER__) return;
    window.__INFINITY_LOADER__ = true;

    // Base do servidor, derivada do próprio script (respeita BaseUrl/proxy): .../Infinity/Web/js/infinity-loader.js?v=x
    var me = document.currentScript;
    var src = me ? me.src : '';
    var cut = src.indexOf('/Infinity/Web/');
    if (cut < 0) {
        console.warn('[Infinity] loader: não foi possível descobrir a base do servidor');
        return;
    }
    var base = src.substring(0, cut);
    var version = (src.match(/[?&]v=([^&]+)/) || [])[1] || '0';

    function asset(path) {
        return base + '/Infinity/Web/' + path + '?v=' + encodeURIComponent(version);
    }

    function addCss(href, id) {
        if (document.getElementById(id)) return;
        var l = document.createElement('link');
        l.rel = 'stylesheet';
        l.href = href;
        l.id = id;
        document.head.appendChild(l);
    }

    // Scripts em sequência: o slideshow depende de marked/DOMPurify e da config já definida.
    function addScripts(list, done) {
        if (!list.length) { if (done) done(); return; }
        var s = document.createElement('script');
        s.src = list[0];
        s.onload = s.onerror = function () { addScripts(list.slice(1), done); };
        document.head.appendChild(s);
    }

    fetch(base + '/Infinity/Config', { credentials: 'same-origin', cache: 'no-store' })
        .then(function (r) { return r.ok ? r.json() : null; })
        .then(function (cfg) {
            if (!cfg || cfg.enableTheme === false) {
                console.log('[Infinity] tema desativado no plugin');
                return;
            }

            window.__INFINITY_PLUGIN__ = { version: cfg.version, base: base, config: cfg };

            addCss(asset('css/finity-complete.css'), 'infinity-css-theme');
            if (cfg.enableDashboardTheme) addCss(asset('css/dashboard.css'), 'infinity-css-dashboard');
            if (cfg.enableSlideshow) addCss(asset('css/slideshowpure.css'), 'infinity-css-slideshow');
            // Por último: as cores e a fonte do painel sobrescrevem os padrões do tema
            addCss(base + '/Infinity/Theme.css?t=' + Date.now(), 'infinity-css-vars');

            var scripts = [];
            if (cfg.enableSlideshow) {
                scripts.push(asset('vendor/marked.min.js'), asset('vendor/purify.min.js'));
                scripts.push(asset('js/slideshowpure.js'), asset('js/clickableSlideshow.js'));
            }
            if (cfg.enableClickableTitles) scripts.push(asset('js/clickableTitles.js'));
            addScripts(scripts, function () {
                console.log('[Infinity] plugin ' + cfg.version + ' carregado');
            });
        })
        .catch(function (e) {
            console.warn('[Infinity] loader: falha ao ler /Infinity/Config:', e && e.message);
        });
})();
