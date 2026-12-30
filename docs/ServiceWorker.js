const cacheName = "TW0CATS GAMES LTD-Peanut-GB-Unity-1.0.0";
const contentToCache = [
    "Build/240e2e4551311e89f32d4a329f3fdee3.loader.js",
    "Build/9d8428cfc8eba5ca25303b363866f688.framework.js.unityweb",
    "Build/b1ea485d89ba32dfc8c7161ab3e998b3.data.unityweb",
    "Build/3f29671ca4d7e6f2dc059d572c669ea3.wasm.unityweb",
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
