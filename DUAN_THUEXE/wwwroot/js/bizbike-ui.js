/* =====================================================================
   BIZBIKE - Hiệu ứng giao diện dùng chung cho mọi trang
   1. Màn hình chờ có xe chạy        7. Nghiêng thẻ 3D + ánh sáng
   2. Header co lại khi cuộn         8. Đếm số
   3. Xe chạy theo thanh tiến trình  9. Gợn sóng khi bấm nút
   4. Hiện dần khi cuộn tới         10. Nút hút theo con trỏ
   5. Chữ tiêu đề bay vào           11. Nút lên đầu trang
   6. Đường đi 4 bước có xe chạy    12. Chuyển trang mượt, xe chạy ở chân trang
   ===================================================================== */
(function () {
    'use strict';

    var doc = document, root = doc.documentElement;
    var reduce = window.matchMedia && matchMedia('(prefers-reduced-motion: reduce)').matches;
    var fine = window.matchMedia && matchMedia('(hover: hover) and (pointer: fine)').matches;
    var hasBike = !!window.BizBike;

    function $(s, c) { return (c || doc).querySelector(s); }
    function $$(s, c) { return Array.prototype.slice.call((c || doc).querySelectorAll(s)); }
    function clamp(v, a, b) { return v < a ? a : (v > b ? b : v); }
    function ease(t) { return 1 - Math.pow(1 - t, 4); }
    function safe(fn) { try { fn(); } catch (e) { if (window.console) console.error('[BIZBIKE UI]', e); } }

    /* ---------- 1. Màn hình chờ ---------- */
    function preloader() {
        var pre = $('#bz-preloader'); if (!pre) return;
        if (root.classList.contains('bz-no-pre') || reduce || !hasBike) { pre.parentNode.removeChild(pre); return; }

        var road = $('.bz-pre-road', pre), host = $('.bz-pre-bike', pre), pctEl = $('.bz-pre-pct', pre), fill = $('.bz-pre-fill', pre);
        var BW = 210, bike = BizBike.create({ beam: true });
        bike.el.style.width = BW + 'px'; bike.el.style.height = (BW * 190 / 320) + 'px'; bike.setScale(BW / 320);
        host.appendChild(bike.el);

        var t0 = performance.now(), last = t0, MIN = 1800, loaded = doc.readyState === 'complete', p = 0, x = 0, finished = false;
        window.addEventListener('load', function () { loaded = true; });

        function frame(now) {
            var dt = Math.min((now - last) / 1000, 0.05); last = now;
            var el = now - t0;
            var target = loaded ? clamp(el / MIN, 0, 1) * 100 : Math.min(88, el / MIN * 88);
            p += (target - p) * Math.min(1, dt * 5);
            var rw = road.clientWidth, nx = (p / 100) * (rw - BW * 0.9);
            var sp = Math.max(160, (nx - x) / Math.max(dt, 0.001)); x = nx;
            host.style.transform = 'translate3d(' + x.toFixed(1) + 'px,0,0)';
            fill.style.width = p.toFixed(1) + '%';
            pctEl.textContent = Math.round(p) + '%';
            bike.tick(dt, sp);

            if (!finished && loaded && el >= MIN && p > 99) {
                finished = true; bike.wheelie(17, 650);
                try { sessionStorage.setItem('bz-seen', '1'); } catch (e) { }
                setTimeout(function () { pre.classList.add('is-done'); }, 520);
                setTimeout(function () { if (pre.parentNode) pre.parentNode.removeChild(pre); root.classList.add('bz-loaded'); }, 1300);
            }
            if (!finished || now - t0 < MIN + 800) requestAnimationFrame(frame);
        }
        requestAnimationFrame(frame);
    }

    /* ---------- 2 + 3. Header + xe chạy theo thanh tiến trình ---------- */
    function header() {
        var h = $('.main-header'); if (!h) return;
        var bar = $('.bz-progress-bar', h), bikeHost = $('.bz-progress-bike', h), BW = 42, bike = null;
        if (bikeHost && hasBike && !reduce) {
            bike = BizBike.create(); bike.el.style.width = BW + 'px'; bike.el.style.height = (BW * 190 / 320) + 'px'; bike.setScale(BW / 320);
            bikeHost.appendChild(bike.el);
        }
        // đánh dấu mục menu đang mở
        var path = location.pathname.toLowerCase().replace(/\/+$/, '') || '/';
        $$('.menu-link', h).forEach(function (a) {
            if ((a.getAttribute('href') || '#').charAt(0) === '#') return;        // link chưa làm (href="#") thì bỏ qua
            var ap = (a.pathname || '').toLowerCase().replace(/\/+$/, '') || '/';
            var home = ap === '/' || ap === '/home' || ap === '/home/index';
            var pageHome = path === '/' || path === '/home' || path === '/home/index';
            if ((home && pageHome) || (!home && ap !== '/' && path.indexOf(ap) === 0)) a.classList.add('is-active');
        });
        // nút menu trên điện thoại
        var burger = $('.bz-burger', h), menu = $('.menu', h);
        if (burger && menu) burger.addEventListener('click', function () {
            var o = menu.classList.toggle('is-open'); burger.classList.toggle('is-open', o); burger.setAttribute('aria-expanded', o);
        });

        var lastY = window.scrollY, lastT = performance.now(), px = 0, spd = 0, active = false, ticking = false;
        function update() {
            var y = window.scrollY, max = Math.max(1, doc.documentElement.scrollHeight - window.innerHeight);
            var pct = clamp(y / max, 0, 1);
            h.classList.toggle('is-scrolled', y > 24);
            if (bar) bar.style.transform = 'scaleX(' + pct.toFixed(4) + ')';
            if (bikeHost) {
                var w = h.clientWidth; px = pct * (w - BW);
                bikeHost.style.transform = 'translate3d(' + px.toFixed(1) + 'px,0,0)';
            }
        }
        function loop(now) {
            var dt = Math.min((now - lastT) / 1000, 0.05); lastT = now;
            var y = window.scrollY, v = Math.abs(y - lastY) / Math.max(dt, 0.001); lastY = y;
            spd += (clamp(v * 0.9, 0, 1400) - spd) * Math.min(1, dt * 8);
            if (bike) bike.tick(dt, spd + 20);
            if (spd > 3) requestAnimationFrame(loop); else { active = false; }
        }
        window.addEventListener('scroll', function () {
            if (!ticking) { ticking = true; requestAnimationFrame(function () { update(); ticking = false; }); }
            if (bike && !active) { active = true; lastT = performance.now(); lastY = window.scrollY; spd = 40; requestAnimationFrame(loop); }
        }, { passive: true });
        window.addEventListener('resize', update);
        update();
    }

    /* ---------- 5. Tách chữ để bay vào ---------- */
    function splitText() {
        $$('[data-split]').forEach(function (el) {
            var i = 0;
            (function walk(node) {
                Array.prototype.slice.call(node.childNodes).forEach(function (n) {
                    if (n.nodeType === 3) {
                        var frag = doc.createDocumentFragment();
                        n.textContent.split(/(\s+)/).forEach(function (part) {
                            if (!part) return;
                            if (/^\s+$/.test(part)) { frag.appendChild(doc.createTextNode(' ')); return; }
                            var w = doc.createElement('span'); w.className = 'bz-word';
                            Array.prototype.forEach.call(part, function (ch) {
                                var c = doc.createElement('span'); c.className = 'bz-char'; c.textContent = ch; c.style.setProperty('--i', i++); w.appendChild(c);
                            });
                            frag.appendChild(w);
                        });
                        node.replaceChild(frag, n);
                    } else if (n.nodeType === 1) walk(n);
                });
            })(el);
            el.classList.add('is-split');
        });
    }

    /* ---------- 4. Hiện dần khi cuộn tới ---------- */
    var REVEAL = '.rent-title,.rent-sub,.filter-bar,.rent-card,.empty-box,.guide-title,.guide-sub,.guide-step,.guide-section,.guide-cta-box,' +
        '.detail-card,.detail-img,.breadcrumb-bar,.related-title,.bz-section-head,.bz-feature,.bz-stat,.bz-tl-step,.bz-cta-inner,[data-reveal]';
    function reveal() {
        var els = $$(REVEAL); if (!els.length) return;
        if (reduce || !('IntersectionObserver' in window)) { els.forEach(function (e) { e.classList.add('is-in'); }); return; }
        els.forEach(function (el) {
            var sib = $$(REVEAL, el.parentNode).filter(function (s) { return s.parentNode === el.parentNode; });
            var idx = Math.max(0, sib.indexOf(el));
            el.style.setProperty('--d', Math.min(idx, 8) * 80 + 'ms');
            el.classList.add('bz-reveal');
        });
        var io = new IntersectionObserver(function (en) {
            en.forEach(function (e) {
                if (!e.isIntersecting) return;
                var el = e.target; el.classList.add('is-in'); io.unobserve(el);
                setTimeout(function () { el.classList.remove('bz-reveal'); el.style.removeProperty('--d'); }, 1400);   // trả lại hover/transform bình thường
            });
        }, { threshold: 0.12, rootMargin: '0px 0px -6% 0px' });
        els.forEach(function (el) { io.observe(el); });
    }

    /* ---------- 8. Đếm số ---------- */
    function counters() {
        var els = $$('[data-count]'); if (!els.length) return;
        function run(el) {
            var to = parseFloat(el.getAttribute('data-count')) || 0, suf = el.getAttribute('data-suffix') || '';
            if (reduce) { el.textContent = Math.round(to).toLocaleString('vi-VN') + suf; return; }
            var t0 = performance.now(), D = 1900;
            (function step(now) {
                var k = clamp((now - t0) / D, 0, 1);
                el.textContent = Math.round(to * ease(k)).toLocaleString('vi-VN') + suf;
                if (k < 1) requestAnimationFrame(step);
            })(t0);
        }
        if (!('IntersectionObserver' in window)) { els.forEach(run); return; }
        var io = new IntersectionObserver(function (en) { en.forEach(function (e) { if (e.isIntersecting) { run(e.target); io.unobserve(e.target); } }); }, { threshold: 0.4 });
        els.forEach(function (el) { el.textContent = '0' + (el.getAttribute('data-suffix') || ''); io.observe(el); });
    }

    /* ---------- 7. Nghiêng thẻ 3D + ánh sáng ---------- */
    function tilt() {
        if (!fine || reduce) return;
        var SEL = '.rent-card,.bz-feature,.guide-step,.bz-car', cur = null;
        function reset(el) { if (!el) return; el.style.transform = ''; el.classList.remove('bz-tilting'); var g = $('.bz-glare', el); if (g) g.style.opacity = 0; }
        doc.addEventListener('mousemove', function (e) {
            var el = e.target.closest ? e.target.closest(SEL) : null;
            if (el !== cur) { reset(cur); cur = el; }
            if (!el || el.classList.contains('bz-reveal')) return;
            var r = el.getBoundingClientRect(), px = (e.clientX - r.left) / r.width, py = (e.clientY - r.top) / r.height;
            var lift = el.classList.contains('rent-card') ? -8 : -6;
            el.classList.add('bz-tilting');
            el.style.transform = 'perspective(900px) rotateX(' + ((0.5 - py) * 9).toFixed(2) + 'deg) rotateY(' + ((px - 0.5) * 11).toFixed(2) + 'deg) translateY(' + lift + 'px)';
            var g = $('.bz-glare', el);
            if (!g) { g = doc.createElement('span'); g.className = 'bz-glare'; el.appendChild(g); }
            g.style.opacity = 1; g.style.background = 'radial-gradient(circle at ' + (px * 100).toFixed(1) + '% ' + (py * 100).toFixed(1) + '%, rgba(255,255,255,.34), rgba(255,255,255,0) 55%)';
        }, { passive: true });
        doc.addEventListener('mouseleave', function () { reset(cur); cur = null; });
    }

    /* ---------- 9. Gợn sóng khi bấm nút ---------- */
    function ripple() {
        var SEL = '.btn-rent,.filter-btn,.bz-btn,.bz-search-btn,.guide-cta,.btn-list-bike,.bz-top';
        doc.addEventListener('pointerdown', function (e) {
            var b = e.target.closest ? e.target.closest(SEL) : null; if (!b || b.classList.contains('btn-disabled')) return;
            var r = b.getBoundingClientRect(), d = Math.max(r.width, r.height) * 2, s = doc.createElement('span');
            s.className = 'bz-ripple'; s.style.width = s.style.height = d + 'px';
            s.style.left = (e.clientX - r.left - d / 2) + 'px'; s.style.top = (e.clientY - r.top - d / 2) + 'px';
            b.appendChild(s); setTimeout(function () { if (s.parentNode) s.parentNode.removeChild(s); }, 700);
        });
    }

    /* ---------- 10. Nút hút theo con trỏ ---------- */
    function magnetic() {
        if (!fine || reduce) return;
        $$('.bz-magnetic').forEach(function (b) {
            b.addEventListener('mousemove', function (e) {
                var r = b.getBoundingClientRect();
                b.style.transform = 'translate(' + ((e.clientX - r.left - r.width / 2) * 0.22).toFixed(1) + 'px,' + ((e.clientY - r.top - r.height / 2) * 0.32).toFixed(1) + 'px)';
            });
            b.addEventListener('mouseleave', function () { b.style.transform = ''; });
        });
    }

    /* ---------- 11. Nút lên đầu trang (vòng tròn hiện % đã cuộn) ---------- */
    function toTop() {
        var b = $('#bz-top'); if (!b) return; var ring = $('.bz-ring-fg', b), C = 2 * Math.PI * 22, ticking = false;
        b.addEventListener('click', function () { window.scrollTo({ top: 0, behavior: reduce ? 'auto' : 'smooth' }); });
        function up() {
            var y = window.scrollY, max = Math.max(1, doc.documentElement.scrollHeight - window.innerHeight);
            b.classList.toggle('is-show', y > 520);
            if (ring) ring.style.strokeDashoffset = (C * (1 - clamp(y / max, 0, 1))).toFixed(1);
        }
        window.addEventListener('scroll', function () { if (!ticking) { ticking = true; requestAnimationFrame(function () { up(); ticking = false; }); } }, { passive: true });
        up();
    }

    /* ---------- 6. Đường đi 4 bước, xe chạy theo thanh cuộn ---------- */
    function timeline() {
        var tl = $('.bz-timeline'); if (!tl) return;
        var road = $('.bz-tl-road', tl), host = $('.bz-tl-bike', tl), fill = $('.bz-tl-fill', tl), steps = $$('.bz-tl-step', tl);
        var BW = 112, bike = null;
        if (hasBike && host && !reduce) {
            bike = BizBike.create({ beam: true }); bike.el.style.width = BW + 'px'; bike.el.style.height = (BW * 190 / 320) + 'px'; bike.setScale(BW / 320); host.appendChild(bike.el);
        }
        var x = 0, shown = 0, last = performance.now(), raf = 0, idle = 0;
        function target() {
            var r = tl.getBoundingClientRect(), vh = window.innerHeight;
            return clamp((vh * 0.88 - r.top) / (vh * 0.62), 0, 1);
        }
        function loop(now) {
            var dt = Math.min((now - last) / 1000, 0.05); last = now;
            var rw = road.clientWidth, goal = target();
            shown += (goal - shown) * Math.min(1, dt * 4.5);                    // xe chạy theo, hơi trễ cho mượt
            var nx = shown * (rw - BW * 0.82), vx = (nx - x) / Math.max(dt, 0.001); x = nx;
            if (host) host.style.transform = 'translate3d(' + x.toFixed(1) + 'px,0,0)';
            if (fill) fill.style.width = (shown * 100).toFixed(1) + '%';
            steps.forEach(function (s, i) { s.classList.toggle('is-on', shown >= (i + 0.55) / steps.length - 0.06); });
            if (bike) bike.tick(dt, Math.max(30, Math.abs(vx)));
            if (Math.abs(vx) > 2 || Math.abs(goal - shown) > 0.002) { idle = 0; raf = requestAnimationFrame(loop); }
            else if (++idle < 30) raf = requestAnimationFrame(loop); else raf = 0;
        }
        function wake() { if (!raf) { last = performance.now(); idle = 0; raf = requestAnimationFrame(loop); } }
        window.addEventListener('scroll', wake, { passive: true }); window.addEventListener('resize', wake);
        wake();
    }

    /* ---------- 12a. Chuyển trang mượt ---------- */
    function pageTransition() {
        if (reduce) return;
        doc.addEventListener('click', function (e) {
            if (e.defaultPrevented || e.button !== 0 || e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
            var a = e.target.closest ? e.target.closest('a[href]') : null; if (!a) return;
            if ((a.target && a.target !== '_self') || a.hasAttribute('download')) return;
            var u; try { u = new URL(a.href, location.href); } catch (x) { return; }
            if (u.origin !== location.origin || /^(mailto|tel|javascript):/i.test(a.getAttribute('href'))) return;
            if (u.pathname === location.pathname && u.search === location.search) return;       // link neo #...
            e.preventDefault(); root.classList.add('bz-leaving');
            setTimeout(function () { location.href = a.href; }, 280);
        });
        window.addEventListener('pageshow', function (e) { if (e.persisted) root.classList.remove('bz-leaving'); });
    }

    /* ---------- 12b. Xe chạy ngang chân trang ---------- */
    function footerRider() {
        var road = $('.bz-footer-road'), host = road && $('.bz-footer-bike', road); if (!road || !host || !hasBike || reduce) return;
        var BW = 120, bike = BizBike.create({ beam: true }); bike.el.style.width = BW + 'px'; bike.el.style.height = (BW * 190 / 320) + 'px'; bike.setScale(BW / 320); host.appendChild(bike.el);
        var vis = false, riding = false, x = -BW * 1.2, next = 0, last = 0, raf = 0, SP = 300;
        function loop(now) {
            if (!vis) { raf = 0; return; }
            var dt = Math.min((now - last) / 1000, 0.05); last = now;
            if (!riding && now >= next) { riding = true; x = -BW * 2; }
            if (riding) {
                x += SP * dt; bike.tick(dt, SP);
                host.style.transform = 'translate3d(' + x.toFixed(1) + 'px,0,0)';
                if (x > road.clientWidth + BW * 2.2) { riding = false; next = now + 9000 + Math.random() * 6000; }
            }
            raf = requestAnimationFrame(loop);
        }
        new IntersectionObserver(function (en) {
            vis = en[0].isIntersecting;
            if (vis && !raf) { last = performance.now(); if (!next) next = last + 900; raf = requestAnimationFrame(loop); }
        }, { threshold: 0.1 }).observe(road);
    }

    /* ---------- Trang chi tiết xe: phóng to ảnh theo con trỏ ---------- */
    function detailZoom() {
        var img = $('.detail-img'); if (!img || !fine || reduce) return;
        var w = doc.createElement('div'); w.className = 'bz-zoomwrap'; img.parentNode.insertBefore(w, img); w.appendChild(img);
        w.addEventListener('mousemove', function (e) {
            var r = w.getBoundingClientRect();
            img.style.transformOrigin = ((e.clientX - r.left) / r.width * 100).toFixed(1) + '% ' + ((e.clientY - r.top) / r.height * 100).toFixed(1) + '%';
            img.style.transform = 'scale(1.16)';
        });
        w.addEventListener('mouseleave', function () { img.style.transform = ''; });
    }

    /* ---------- khởi động ---------- */
    function init() {
        root.classList.add('bz-js');
        [splitText, header, reveal, counters, tilt, ripple, magnetic, toTop, timeline, pageTransition, footerRider, detailZoom, preloader].forEach(safe);
    }
    if (doc.readyState === 'loading') doc.addEventListener('DOMContentLoaded', init); else init();
})();