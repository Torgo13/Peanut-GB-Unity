const cacheName = "TW0CATS GAMES LTD-Peanut-GB-Unity-1.0.0";
const contentToCache = [
    "Build/d123367a568a18d40429f90c1c3dc73d.loader.js",
    "Build/9d8428cfc8eba5ca25303b363866f688.framework.js.unityweb",
    "Build/23e9ba19bd6d1e554e1a072c38d96e2b.data.unityweb",
    "Build/feaafbcaa08e322c875a52254f8f1b52.wasm.unityweb",
    "TemplateData/style.css"

];

self.addEventListener('install', function (e) {
    console.log('[Service Worker] Install');
    
    e.waitUntil((async function () {
      const cache = await caches.open(cacheName);
      console.log('[Service Worker] Caching all: app shell and content');
      await cache.addAll(contentToCache);
    })());
});

self.addEventListener('fetch', function (e) {
    e.respondWith((async function () {
      let response = await caches.match(e.request);
      console.log(`[Service Worker] Fetching resource: ${e.request.url}`);
      if (response) { return response; }

      response = await fetch(e.request);
      const cache = await caches.open(cacheName);
      console.log(`[Service Worker] Caching new resource: ${e.request.url}`);
      cache.put(e.request, response.clone());
      return response;
    })());
});
