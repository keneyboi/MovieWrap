// Small progressive-enhancement script: fade sections in on scroll.
// Add class="reveal" to any element. If JS/IntersectionObserver is unavailable, it stays visible.
(function () {
    "use strict";
    function initReveal() {
        var items = document.querySelectorAll(".reveal");
        if (!items.length || !("IntersectionObserver" in window)) return;
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (e) {
                if (e.isIntersecting) {
                    e.target.classList.remove("reveal-init");
                    e.target.classList.add("in-view");
                    observer.unobserve(e.target);
                }
            });
        }, { threshold: 0.12 });
        items.forEach(function (el) { el.classList.add("reveal-init"); observer.observe(el); });
    }
    document.addEventListener("DOMContentLoaded", initReveal);
    // Re-run after Blazor enhanced navigation
    if (window.Blazor) { window.Blazor.addEventListener("enhancedload", initReveal); }

    window.kinoCarousel = {
        init: function (container) {
            if (!container) return;
            var update = function () {
                var rect = container.getBoundingClientRect();
                var centerX = rect.left + rect.width / 2;
                var cards = container.querySelectorAll(".carousel-card");
                var closest = null;
                var minDist = Infinity;
                cards.forEach(function (card) {
                    var cr = card.getBoundingClientRect();
                    var cardCenter = cr.left + cr.width / 2;
                    var dist = Math.abs(centerX - cardCenter);
                    if (dist < minDist) {
                        minDist = dist;
                        closest = card;
                    }
                });
                cards.forEach(function (card) {
                    card.classList.toggle("is-centered", card === closest);
                });
            };
            container.addEventListener("scroll", update, { passive: true });
            window.addEventListener("resize", update, { passive: true });
            requestAnimationFrame(update);
        },
        scrollToId: function (container, movieId) {
            if (!container) return;
            var el = container.querySelector('[data-movie-id="' + movieId + '"]');
            if (el && el.scrollIntoView) {
                el.scrollIntoView({ behavior: "smooth", inline: "center", block: "nearest" });
            }
        }
    };

    window.kinoColor = {
        getTopThreeColors: function (url) {
            return new Promise(function (resolve) {
                var fallback = [
                    "rgba(37, 99, 235, 0.28)",
                    "rgba(20, 21, 24, 0.22)",
                    "rgba(107, 114, 128, 0.25)"
                ];
                if (!url) { resolve(fallback); return; }
                var img = new Image();
                img.crossOrigin = "anonymous";
                img.onload = function () {
                    try {
                        var canvas = document.createElement("canvas");
                        canvas.width = 24;
                        canvas.height = 24;
                        var ctx = canvas.getContext("2d");
                        ctx.drawImage(img, 0, 0, 24, 24);
                        var data = ctx.getImageData(0, 0, 24, 24).data;
                        var buckets = {};
                        for (var i = 0; i < data.length; i += 4) {
                            var r = data[i], g = data[i + 1], b = data[i + 2];
                            var max = Math.max(r, g, b), min = Math.min(r, g, b);
                            if (max < 25 || min > 235) continue;
                            var qr = Math.round(r / 32) * 32;
                            var qg = Math.round(g / 32) * 32;
                            var qb = Math.round(b / 32) * 32;
                            var key = qr + "," + qg + "," + qb;
                            if (!buckets[key]) buckets[key] = { r: 0, g: 0, b: 0, count: 0 };
                            buckets[key].r += r;
                            buckets[key].g += g;
                            buckets[key].b += b;
                            buckets[key].count++;
                        }
                        var sorted = Object.values(buckets).sort(function (a, b) { return b.count - a.count; });
                        if (sorted.length === 0) { resolve(fallback); return; }

                        var picked = [];
                        var thresholds = [95, 55, 0];
                        for (var t = 0; t < thresholds.length && picked.length < 3; t++) {
                            for (var s = 0; s < sorted.length && picked.length < 3; s++) {
                                var cand = sorted[s];
                                var cr = Math.round(cand.r / cand.count);
                                var cg = Math.round(cand.g / cand.count);
                                var cb = Math.round(cand.b / cand.count);
                                var tooClose = picked.some(function (p) {
                                    var dr = cr - p.r, dg = cg - p.g, db = cb - p.b;
                                    return Math.sqrt(dr * dr + dg * dg + db * db) < thresholds[t];
                                });
                                if (!tooClose) {
                                    picked.push({ r: cr, g: cg, b: cb });
                                }
                            }
                        }

                        var colors = [];
                        for (var j = 0; j < 3; j++) {
                            var c = picked[j % picked.length];
                            colors.push("rgba(" + c.r + ", " + c.g + ", " + c.b + ", 0.65)");
                        }
                        resolve(colors);
                    } catch (e) {
                        resolve(fallback);
                    }
                };
                img.onerror = function () { resolve(fallback); };
                img.src = url;
            });
        }
    };

    window.kinoTheme = {
        init: function () {
            var saved = localStorage.getItem("kino-theme");
            var prefersDark = window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches;
            var dark = saved ? saved === "dark" : prefersDark;
            document.documentElement.classList.toggle("dark", dark);
            return dark;
        },
        toggle: function () {
            var dark = !document.documentElement.classList.contains("dark");
            document.documentElement.classList.toggle("dark", dark);
            localStorage.setItem("kino-theme", dark ? "dark" : "light");
            return dark;
        },
        isDark: function () {
            return document.documentElement.classList.contains("dark");
        }
    };
    window.kinoSession = {
        save: function (email) {
            if (email) localStorage.setItem("kino-user-email", email);
        },
        get: function () {
            return localStorage.getItem("kino-user-email");
        },
        clear: function () {
            localStorage.removeItem("kino-user-email");
        }
    };

    window.kinoNav = {
        updateSlider: function () {
            var list = document.querySelector("[data-nav-list]");
            var slider = document.querySelector("[data-nav-slider]");
            if (!list || !slider) return;
            var active = list.querySelector(".nav-link-active");
            if (!active || window.innerWidth < 768) {
                slider.style.opacity = "0";
                return;
            }
            slider.style.opacity = "1";
            slider.style.width = active.offsetWidth + "px";
            slider.style.transform = "translateX(" + active.offsetLeft + "px)";
        }
    };
    window.addEventListener("resize", window.kinoNav.updateSlider, { passive: true });
    if (window.Blazor) {
        window.Blazor.addEventListener("enhancedload", function () {
            window.kinoTheme.init();
            requestAnimationFrame(window.kinoNav.updateSlider);
        });
    }
})();
