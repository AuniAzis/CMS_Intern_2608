// Service Worker for ViTrox Academy CMS PWA
const CACHE_NAME = 'va-cms-cache-v1';
const OFFLINE_URL = '/offline.html';

// Files to pre-cache for the app shell
const PRE_CACHE = [
    OFFLINE_URL,
    '/css/bootstrap/bootstrap.min.css',
    '/css/site.css',
    '/images/NEW_logo.png'
];

self.addEventListener('install', event => {
    event.waitUntil(
        caches.open(CACHE_NAME).then(cache => cache.addAll(PRE_CACHE))
    );
    self.skipWaiting();
});

self.addEventListener('activate', event => {
    // Clean up old caches
    event.waitUntil(
        caches.keys().then(keys =>
            Promise.all(keys.filter(k => k !== CACHE_NAME).map(k => caches.delete(k)))
        )
    );
    self.clients.claim();
});

self.addEventListener('fetch', event => {
    // Never intercept Blazor SignalR hub or framework requests
    if (event.request.url.indexOf('_blazor') !== -1 ||
        event.request.url.indexOf('_framework') !== -1) {
        return;
    }

    // Only handle navigation requests for offline fallback
    if (event.request.mode === 'navigate') {
        event.respondWith(
            fetch(event.request).catch(() => caches.match(OFFLINE_URL))
        );
    }
});
