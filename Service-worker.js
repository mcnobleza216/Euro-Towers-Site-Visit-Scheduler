////const CACHE_NAME = "etii-cache-v1";
////const urlsToCache = [
////    "/LoanCalculator",
////    "/Content/Components/Content/css/style.css",
////    "/Content/Components/Content/css/font-awesome.min.css",
////    "/Content/Components/Content/css/dashboard/LoanCalculator/page.css",
////    "/icon-96x96.png",
////    "/Content/Source.json"
    
////];

////self.addEventListener("install", event => {
////    event.waitUntil(
////        caches.open(CACHE_NAME).then(cache => {
////            return cache.addAll(urlsToCache);
////        })
////    );
////});

//////self.addEventListener("fetch", event => {
//////    event.respondWith(
//////        caches.match(event.request).then(response => {
//////            return response || fetch(event.request);
//////        })
//////    );
//////});
////self.addEventListener("fetch", event => {
////    event.respondWith(
////        caches.match(event.request).then(response => {
////            return response || fetch(event.request).catch(() => {
////                if (event.request.mode === "navigate") {
////                    return caches.match("/LoanCalculator"); // fallback
////                }
////            });
////        })
////    );
////});


////self.addEventListener("activate", event => {
////    event.waitUntil(
////        caches.keys().then(cacheNames => {
////            return Promise.all(
////                cacheNames.map(name => {
////                    if (name !== CACHE_NAME) return caches.delete(name);
////                })
////            );
////        })
////    );
////});


const CACHE_NAME = "etii-cache-v1";
const urlsToCache = [
    "/LoanCalculator",
    "/Content/Components/Content/css/style.css",
    "/Content/Components/Content/css/font-awesome.min.css",
    "/Content/Components/Content/css/dashboard/LoanCalculator/page.css",
    "/icon-96x96.png",
    "/Content/Source.json"
];

self.addEventListener("install", event => {
    event.waitUntil(
        caches.open(CACHE_NAME).then(cache => {
            return cache.addAll(urlsToCache);
        })
    );
});

self.addEventListener("fetch", event => {
    event.respondWith(
        caches.match(event.request).then(response => {
            return (
                response ||
                fetch(event.request).catch(() => {
                    if (event.request.mode === "navigate") {
                        // Fallback to main app shell
                        return caches.match("/LoanCalculator");
                    }
                })
            );
        })
    );
});

self.addEventListener("activate", event => {
    event.waitUntil(
        caches.keys().then(cacheNames => {
            return Promise.all(
                cacheNames.map(name => {
                    if (name !== CACHE_NAME) return caches.delete(name);
                })
            );
        })
    );
});
