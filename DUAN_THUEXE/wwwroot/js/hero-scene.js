/* =====================================================================
   BIZBIKE - Cảnh xe máy chạy trên trang chủ (canvas + SVG)
   - Nhiều lớp nền cuộn với tốc độ khác nhau (parallax)
   - Bánh xe quay đúng bằng quãng đường mặt đường chạy qua
   - Rê chuột để tăng tốc, bấm vào xe để bốc đầu
   ===================================================================== */
(function () {
    'use strict';

    var hero = document.querySelector('.bz-hero');
    if (!hero || !window.BizBike) return;

    var back = hero.querySelector('.bz-scene-back');
    var front = hero.querySelector('.bz-scene-front');
    var host = hero.querySelector('.bz-bike-host');
    var hit = hero.querySelector('.bz-bike-hit');
    var inner = hero.querySelector('.bz-hero-inner');
    var speedoEl = hero.querySelector('[data-speedo]');
    if (!back || !front || !host) return;

    var bctx = back.getContext('2d'), fctx = front.getContext('2d');
    var reduce = window.matchMedia && matchMedia('(prefers-reduced-motion: reduce)').matches;

    var bike = BizBike.create({ beam: true });
    host.insertBefore(bike.el, host.firstChild);

    function clamp(v, a, b) { return v < a ? a : (v > b ? b : v); }
    function rng(seed) {                                  // bộ random cố định -> cảnh không bị "nhảy"
        var s = seed >>> 0;
        return function () {
            s = (s + 0x6D2B79F5) >>> 0;
            var t = s; t = Math.imul(t ^ (t >>> 15), t | 1);
            t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
            return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
        };
    }

    /* ---------- trạng thái ---------- */
    var W = 0, H = 0, dpr = 1, hy = 0, roadH = 0, groundY = 0, bikeX = 0, scale = 1;
    var dist = 0, t = 0, v = 0, vTarget = 0, kick = 0, scrollBoost = 0, lastScrollY = window.scrollY, lastScrollT = performance.now();
    var base = 380, inside = false, nextWheelie = 6;
    var stars = [], clouds = [], skyline = [], skyline2 = [], trees = [], gravel = [], lines = [], embers = [];
    var smoke = [], dust = [];
    var SK_P = 2600, TR_P = 1500, GR_P = 1400, LAMP = 560;

    /* ---------- tạo dữ liệu cảnh (phụ thuộc kích thước) ---------- */
    function makeSkyline(seed, hMin, hMax, wMin, wMax) {
        var r = rng(seed), list = [], x = 0;
        while (x < SK_P) {
            var w = wMin + r() * (wMax - wMin), h = (hMin + Math.pow(r(), 1.6) * (hMax - hMin)) * H;
            var b = { x: x, w: w, h: h, win: [], ant: r() < 0.18 };
            var cols = Math.max(1, Math.floor((w - 8) / 13)), rows = Math.floor((h - 14) / 17);
            for (var c = 0; c < cols; c++) for (var rr = 0; rr < rows; rr++) {
                if (r() < 0.3) b.win.push({ x: 6 + c * 13, y: 10 + rr * 17, ph: r() * 6.28, a: 0.35 + r() * 0.5 });
            }
            list.push(b);
            x += w + r() * 14;
        }
        return list;
    }

    function build() {
        var r = rng(7), i;
        stars = []; for (i = 0; i < 90; i++) stars.push({ x: r() * W, y: r() * hy * 0.62, r: 0.4 + r() * 1.3, ph: r() * 6.28 });
        clouds = []; for (i = 0; i < 6; i++) clouds.push({ x: r() * W * 1.4, y: hy * (0.28 + r() * 0.38), w: 160 + r() * 260, h: 14 + r() * 22, s: 4 + r() * 8 });
        skyline = makeSkyline(21, 0.07, 0.22, 34, 84);
        skyline2 = makeSkyline(53, 0.10, 0.34, 44, 108);
        trees = []; var x = 20;
        while (x < TR_P) { trees.push({ x: x, s: 0.7 + r() * 0.8, k: r() < 0.5 ? 0 : 1 }); x += 80 + r() * 110; }
        gravel = []; for (i = 0; i < 70; i++) gravel.push({ x: r() * GR_P, y: hy + roadH * (0.14 + r() * 0.8), r: 0.7 + r() * 1.6, a: 0.08 + r() * 0.18 });
        lines = []; for (i = 0; i < 16; i++) lines.push({ x: r() * W, y: H * (0.1 + r() * 0.55), len: 90 + r() * 260, k: 1.8 + r() * 1.8, a: 0.05 + r() * 0.12 });
        embers = []; for (i = 0; i < 28; i++) embers.push({ x: r() * W, y: H * (0.1 + r() * 0.62), r: 0.8 + r() * 1.8, ph: r() * 6.28, k: 0.15 + r() * 0.4 });
    }

    function resize() {
        var rc = hero.getBoundingClientRect();
        W = Math.max(1, rc.width); H = Math.max(1, rc.height);
        dpr = Math.min(window.devicePixelRatio || 1, 2);
        [back, front].forEach(function (c) {
            c.width = Math.round(W * dpr); c.height = Math.round(H * dpr);
            c.style.width = W + 'px'; c.style.height = H + 'px';
        });
        bctx.setTransform(dpr, 0, 0, dpr, 0, 0); fctx.setTransform(dpr, 0, 0, dpr, 0, 0);

        hy = H * 0.72; roadH = H - hy; groundY = hy + roadH * 0.5;
        var bw = W < 700 ? clamp(W * 0.64, 210, 330) : clamp(H * 0.44, 250, 440);
        scale = bw / 320;
        bike.setScale(scale);
        bikeX = W < 700 ? (W - bw) / 2 : Math.max(W * 0.1, 36);
        host.style.left = bikeX + 'px';
        host.style.top = (groundY - 170 * scale) + 'px';
        host.style.width = bw + 'px';
        bike.el.style.width = bw + 'px';
        bike.el.style.height = (bw * 190 / 320) + 'px';
        build();
    }

    /* ---------- vẽ từng lớp ---------- */
    function repeat(P, factor, cb) {
        var off = (dist * factor) % P;
        for (var x = -off; x < W + 60; x += P) cb(x);
    }

    function drawSun() {
        var cx = W * 0.8, cy = hy - H * 0.21, r = H * 0.15;
        var glow = bctx.createRadialGradient(cx, cy, r * 0.4, cx, cy, r * 3.4);
        glow.addColorStop(0, 'rgba(255,170,90,.55)'); glow.addColorStop(1, 'rgba(255,120,60,0)');
        bctx.fillStyle = glow; bctx.fillRect(cx - r * 3.4, cy - r * 3.4, r * 6.8, r * 6.8);
        var g = bctx.createLinearGradient(0, cy - r, 0, cy + r);
        g.addColorStop(0, '#ffe9a3'); g.addColorStop(0.55, '#ffb15e'); g.addColorStop(1, '#ff6b4a');
        bctx.fillStyle = g; bctx.beginPath(); bctx.arc(cx, cy, r, 0, 6.2832); bctx.fill();
        // các khe ngang (kiểu mặt trời retro) - xoá để lộ bầu trời phía sau
        bctx.globalCompositeOperation = 'destination-out';
        for (var i = 0; i < 6; i++) { var yy = cy + r * (0.12 + i * 0.15), hh = 2 + i * 1.7; bctx.fillRect(cx - r, yy, r * 2, hh); }
        bctx.globalCompositeOperation = 'source-over';
    }

    function ridge(factor, baseY, amp, ph, color) {
        bctx.fillStyle = color; bctx.beginPath(); bctx.moveTo(0, hy);
        var o = dist * factor;
        for (var x = 0; x <= W + 8; x += 8) {
            var X = x + o;
            var y = baseY - amp * (0.55 + 0.28 * Math.sin(X * 0.0042 + ph) + 0.17 * Math.sin(X * 0.011 + ph * 2.1) + 0.08 * Math.sin(X * 0.027 + ph * 3.3));
            bctx.lineTo(x, y);
        }
        bctx.lineTo(W + 8, hy); bctx.closePath(); bctx.fill();
    }

    function drawSkyline(list, factor, color, wAlpha) {
        repeat(SK_P, factor, function (ox) {
            bctx.fillStyle = color;
            var i, b, j, w;
            for (i = 0; i < list.length; i++) {
                b = list[i]; var X = ox + b.x;
                if (X > W + 20 || X + b.w < -20) continue;
                bctx.fillRect(X, hy - b.h, b.w, b.h + 2);
                if (b.ant) bctx.fillRect(X + b.w * 0.5 - 1, hy - b.h - 18, 2, 18);
            }
            bctx.fillStyle = 'rgb(255,208,130)';
            for (i = 0; i < list.length; i++) {
                b = list[i]; var X2 = ox + b.x;
                if (X2 > W + 20 || X2 + b.w < -20) continue;
                for (j = 0; j < b.win.length; j++) {
                    w = b.win[j];
                    bctx.globalAlpha = wAlpha * w.a * (0.72 + 0.28 * Math.sin(t * 0.9 + w.ph));
                    bctx.fillRect(X2 + w.x, hy - b.h + w.y, 5, 7);
                }
            }
            bctx.globalAlpha = 1;
        });
    }

    function drawTrees() {
        repeat(TR_P, 0.5, function (ox) {
            for (var i = 0; i < trees.length; i++) {
                var tr = trees[i], X = ox + tr.x; if (X > W + 80 || X < -80) continue;
                var s = tr.s * H * 0.042, by = hy + roadH * 0.05;
                bctx.fillStyle = '#0c0b12';
                bctx.fillRect(X - s * 0.07, by - s * 1.6, s * 0.14, s * 1.7);
                bctx.beginPath();
                if (tr.k) {                                    // cây tròn
                    bctx.arc(X, by - s * 1.9, s * 0.85, 0, 6.2832); bctx.arc(X - s * 0.6, by - s * 1.5, s * 0.6, 0, 6.2832); bctx.arc(X + s * 0.6, by - s * 1.5, s * 0.6, 0, 6.2832);
                } else {                                       // cây thông
                    bctx.moveTo(X, by - s * 3.1); bctx.lineTo(X + s * 0.8, by - s * 1.2); bctx.lineTo(X - s * 0.8, by - s * 1.2); bctx.closePath();
                    bctx.moveTo(X, by - s * 2.4); bctx.lineTo(X + s * 1.0, by - s * 0.5); bctx.lineTo(X - s * 1.0, by - s * 0.5); bctx.closePath();
                }
                bctx.fill();
            }
        });
    }

    function drawLamps() {
        var off = (dist * 0.85) % LAMP, ph = H * 0.3;
        for (var x = -off + LAMP * 0.3; x < W + 80; x += LAMP) {
            var by = hy + roadH * 0.04;
            bctx.strokeStyle = '#0a0a0e'; bctx.lineWidth = 3.4; bctx.lineCap = 'round';
            bctx.beginPath(); bctx.moveTo(x, by); bctx.lineTo(x, by - ph); bctx.quadraticCurveTo(x, by - ph - 14, x + 20, by - ph - 12); bctx.stroke();
            var lx = x + 22, ly = by - ph - 11;
            var g = bctx.createRadialGradient(lx, ly, 0, lx, ly, H * 0.2);
            g.addColorStop(0, 'rgba(255,214,140,.55)'); g.addColorStop(1, 'rgba(255,170,80,0)');
            bctx.globalCompositeOperation = 'lighter'; bctx.fillStyle = g; bctx.fillRect(lx - H * 0.2, ly - H * 0.2, H * 0.4, H * 0.4);
            bctx.globalCompositeOperation = 'source-over';
            bctx.fillStyle = '#fff1c2'; bctx.beginPath(); bctx.ellipse(lx, ly, 6, 2.6, 0, 0, 6.2832); bctx.fill();
        }
    }

    function drawRoad() {
        var g = bctx.createLinearGradient(0, hy, 0, H);
        g.addColorStop(0, '#2a1f2c'); g.addColorStop(0.18, '#1b1a20'); g.addColorStop(1, '#0b0b0e');
        bctx.fillStyle = g; bctx.fillRect(0, hy, W, roadH);
        // ánh hoàng hôn phản chiếu lên mặt đường
        var s = bctx.createLinearGradient(0, hy, 0, hy + roadH * 0.5);
        s.addColorStop(0, 'rgba(255,140,80,.28)'); s.addColorStop(1, 'rgba(255,140,80,0)');
        bctx.fillStyle = s; bctx.fillRect(0, hy, W, roadH * 0.5);
        // vạch lề (khối vàng/đen chạy theo đường)
        var BL = 34, off = (dist * 1.0) % (BL * 2);
        for (var x = -off; x < W; x += BL * 2) {
            bctx.fillStyle = '#c9a85c'; bctx.fillRect(x, hy, BL, 5);
            bctx.fillStyle = '#2b2a31'; bctx.fillRect(x + BL, hy, BL, 5);
        }
        // sỏi/nhựa đường ở cùng độ sâu với bánh xe -> chạy đúng bằng tốc độ bánh quay
        repeat(GR_P, 1.0, function (ox) {
            bctx.fillStyle = '#fff';
            for (var i = 0; i < gravel.length; i++) {
                var gr = gravel[i], X = ox + gr.x; if (X > W + 4 || X < -4) continue;
                bctx.globalAlpha = gr.a; bctx.beginPath(); bctx.arc(X, gr.y, gr.r, 0, 6.2832); bctx.fill();
            }
            bctx.globalAlpha = 1;
        });
        // vạch kẻ đường ở gần camera hơn nên chạy nhanh hơn
        var DL = 100, DG = 78, doff = (dist * 1.45) % (DL + DG), dy = hy + roadH * 0.84;
        bctx.fillStyle = 'rgba(255,255,255,.82)';
        for (var d = -doff; d < W; d += DL + DG) bctx.fillRect(d, dy, DL, 5);
    }

    function drawBeamGlow() {
        bctx.save();
        bctx.translate(bikeX + 262 * scale, groundY + 2);
        bctx.scale(2.8, 0.26);
        var g = bctx.createRadialGradient(0, 0, 0, 0, 0, 150 * scale);
        g.addColorStop(0, 'rgba(255,240,190,.36)'); g.addColorStop(1, 'rgba(255,240,190,0)');
        bctx.globalCompositeOperation = 'lighter'; bctx.fillStyle = g;
        bctx.beginPath(); bctx.arc(0, 0, 150 * scale, 0, 6.2832); bctx.fill();
        bctx.restore();
    }

    /* ---------- hạt: khói pô, bụi ---------- */
    var smokeAcc = 0, dustAcc = 0;
    function spawn(dt) {
        var hl = parseFloat(host.style.left) || 0, ht = parseFloat(host.style.top) || 0;
        var rate = 24 + clamp(v / 700, 0, 1.4) * 34 + (kick > 80 ? 40 : 0);
        smokeAcc += rate * dt;
        var p, e = bike.point(46, 112);
        while (smokeAcc >= 1 && smoke.length < 160) {
            smokeAcc -= 1;
            smoke.push({ x: hl + e.x, y: ht + e.y, vx: -v * 0.92 - 10 - Math.random() * 40, vy: -14 - Math.random() * 26, r: 2.5 + Math.random() * 2, g: 9 + Math.random() * 16, life: 0, max: 0.8 + Math.random() * 0.7 });
        }
        smokeAcc = Math.min(smokeAcc, 3);
        if (bike.state.pitch < 4) {
            dustAcc += (8 + v / 40) * dt;
            var c = bike.point(72, 168);
            while (dustAcc >= 1 && dust.length < 90) {
                dustAcc -= 1;
                dust.push({ x: hl + c.x, y: ht + c.y, vx: -v * 0.7 - Math.random() * 60, vy: -18 - Math.random() * 46, r: 1.4 + Math.random() * 2.6, life: 0, max: 0.4 + Math.random() * 0.4 });
            }
            dustAcc = Math.min(dustAcc, 3);
        }
    }

    function stepParticles(dt) {
        var i, p;
        for (i = smoke.length - 1; i >= 0; i--) {
            p = smoke[i]; p.life += dt; if (p.life >= p.max) { smoke.splice(i, 1); continue; }
            p.x += p.vx * dt; p.y += p.vy * dt; p.vy -= 10 * dt; p.r += p.g * dt;
        }
        for (i = dust.length - 1; i >= 0; i--) {
            p = dust[i]; p.life += dt; if (p.life >= p.max) { dust.splice(i, 1); continue; }
            p.x += p.vx * dt; p.y += p.vy * dt; p.vy += 120 * dt;
        }
    }

    function drawParticles() {
        var i, p, k;
        for (i = 0; i < smoke.length; i++) {
            p = smoke[i]; k = p.life / p.max;
            bctx.fillStyle = 'rgba(205,205,214,' + (0.22 * (1 - k) * (k < 0.1 ? k * 10 : 1)).toFixed(3) + ')';
            bctx.beginPath(); bctx.arc(p.x, p.y, p.r, 0, 6.2832); bctx.fill();
        }
        for (i = 0; i < dust.length; i++) {
            p = dust[i]; k = p.life / p.max;
            bctx.fillStyle = 'rgba(196,166,124,' + (0.5 * (1 - k)).toFixed(3) + ')';
            bctx.beginPath(); bctx.arc(p.x, p.y, p.r * (1 + k), 0, 6.2832); bctx.fill();
        }
    }

    /* ---------- khung hình ---------- */
    function drawBack() {
        bctx.clearRect(0, 0, W, H);
        // sao
        bctx.fillStyle = '#fff';
        for (var i = 0; i < stars.length; i++) {
            var s = stars[i]; bctx.globalAlpha = 0.25 + 0.55 * (0.5 + 0.5 * Math.sin(t * 1.3 + s.ph));
            bctx.fillRect(s.x, s.y, s.r, s.r);
        }
        bctx.globalAlpha = 1;
        drawSun();
        // mây trôi chậm
        for (i = 0; i < clouds.length; i++) {
            var c = clouds[i], cx = ((c.x - t * c.s - dist * 0.03) % (W + c.w * 2) + (W + c.w * 2)) % (W + c.w * 2) - c.w;
            var cg = bctx.createRadialGradient(cx, c.y, 0, cx, c.y, c.w * 0.5);
            cg.addColorStop(0, 'rgba(255,150,120,.30)'); cg.addColorStop(1, 'rgba(255,150,120,0)');
            bctx.save(); bctx.translate(cx, c.y); bctx.scale(1, c.h / (c.w * 0.5)); bctx.translate(-cx, -c.y);
            bctx.fillStyle = cg; bctx.beginPath(); bctx.arc(cx, c.y, c.w * 0.5, 0, 6.2832); bctx.fill(); bctx.restore();
        }
        ridge(0.04, hy - H * 0.04, H * 0.2, 1.3, 'rgba(70,40,78,.95)');
        ridge(0.09, hy - H * 0.01, H * 0.15, 4.1, 'rgba(38,24,52,.98)');
        drawSkyline(skyline, 0.14, '#241a33', 0.55);
        drawSkyline(skyline2, 0.26, '#15111f', 0.9);
        drawTrees();
        drawLamps();
        drawRoad();
        drawBeamGlow();
        drawParticles();
    }

    function drawFront() {
        fctx.clearRect(0, 0, W, H);
        var boost = clamp((v - 320) / 520, 0.15, 1), i;
        fctx.lineCap = 'round';
        for (i = 0; i < lines.length; i++) {
            var l = lines[i];
            fctx.strokeStyle = 'rgba(255,236,200,' + (l.a * boost * 1.8).toFixed(3) + ')';
            fctx.lineWidth = 1.2;
            fctx.beginPath(); fctx.moveTo(l.x, l.y); fctx.lineTo(l.x + l.len * (0.5 + boost), l.y); fctx.stroke();
        }
        fctx.globalCompositeOperation = 'lighter';
        for (i = 0; i < embers.length; i++) {
            var e = embers[i], a = 0.3 + 0.5 * (0.5 + 0.5 * Math.sin(t * 1.6 + e.ph));
            fctx.fillStyle = 'rgba(255,200,120,' + a.toFixed(2) + ')';
            fctx.beginPath(); fctx.arc(e.x, e.y + Math.sin(t * 0.8 + e.ph) * 6, e.r, 0, 6.2832); fctx.fill();
        }
        fctx.globalCompositeOperation = 'source-over';
    }

    function stepFront(dt) {
        var i, l, e;
        for (i = 0; i < lines.length; i++) {
            l = lines[i]; l.x -= v * l.k * dt;
            if (l.x + l.len * 1.6 < 0) { l.x = W + Math.random() * 200; l.y = H * (0.1 + Math.random() * 0.55); }
        }
        for (i = 0; i < embers.length; i++) {
            e = embers[i]; e.x -= v * e.k * 0.35 * dt;
            if (e.x < -10) { e.x = W + 10; e.y = H * (0.1 + Math.random() * 0.62); }
        }
    }

    var running = false, raf = 0, last = 0;
    function frame(now) {
        raf = requestAnimationFrame(frame);
        var dt = Math.min((now - last) / 1000, 0.05); last = now; if (dt <= 0) return;
        t += dt;

        // tốc độ: chuột + cuộn trang + cú "kick" khi bấm vào xe
        var sy = window.scrollY, sv = Math.abs(sy - lastScrollY) / Math.max(dt, 0.001); lastScrollY = sy;
        scrollBoost += (clamp(sv * 0.25, 0, 500) - scrollBoost) * Math.min(1, dt * 4);
        kick *= Math.exp(-dt * 1.6);
        v += (vTarget + scrollBoost + kick - v) * Math.min(1, dt * 1.8);
        dist += v * dt;

        // thỉnh thoảng tự bốc đầu
        nextWheelie -= dt;
        if (nextWheelie <= 0) { nextWheelie = 9 + Math.random() * 6; if (inside === false) doWheelie(13, 850); }

        bike.tick(dt, v);
        spawn(dt); stepParticles(dt); stepFront(dt);
        drawBack(); drawFront();
        if (speedoEl) speedoEl.textContent = Math.round(v / 11);          // hiển thị km/h giả lập
    }

    function start() { if (running || reduce) return; running = true; last = performance.now(); raf = requestAnimationFrame(frame); }
    function stop() { running = false; cancelAnimationFrame(raf); }

    function doWheelie(deg, ms) {
        bike.wheelie(deg, ms);
        kick = Math.max(kick, 320);
        for (var i = 0; i < 14; i++) smoke.push({ x: parseFloat(host.style.left) + bike.point(46, 112).x, y: parseFloat(host.style.top) + bike.point(46, 112).y, vx: -v - Math.random() * 90, vy: -30 - Math.random() * 40, r: 4 + Math.random() * 4, g: 18 + Math.random() * 18, life: 0, max: 1 + Math.random() * 0.6 });
    }

    /* ---------- tương tác ---------- */
    vTarget = base; v = base;
    hero.addEventListener('mousemove', function (e) {
        var rc = hero.getBoundingClientRect(); inside = true;
        vTarget = base + clamp((e.clientX - rc.left) / rc.width, 0, 1) * 480;
    });
    hero.addEventListener('mouseleave', function () { inside = false; vTarget = base; });
    function bump(e) { e.preventDefault(); doWheelie(17, 1100); }
    if (hit) { hit.addEventListener('click', bump); hit.addEventListener('touchstart', bump, { passive: false }); }

    window.addEventListener('scroll', function () {
        var y = window.scrollY; if (y > H) return;
        if (inner) { inner.style.transform = 'translate3d(0,' + (y * 0.22).toFixed(1) + 'px,0)'; inner.style.opacity = String(clamp(1 - y / (H * 0.9), 0, 1)); }
    }, { passive: true });

    var rzT; window.addEventListener('resize', function () { clearTimeout(rzT); rzT = setTimeout(function () { resize(); if (reduce) renderStatic(); }, 120); });

    function renderStatic() { bike.tick(0.016, 0); drawBack(); drawFront(); }

    // chỉ chạy khi hero đang hiện trên màn hình và tab đang mở
    var visible = true;
    function sync() { (visible && !document.hidden) ? start() : stop(); }
    if ('IntersectionObserver' in window) {
        new IntersectionObserver(function (en) { visible = en[0].isIntersecting; sync(); }, { threshold: 0.02 }).observe(hero);
    }
    document.addEventListener('visibilitychange', sync);

    resize();
    if (reduce) { renderStatic(); } else { sync(); }
    hero.classList.add('is-ready');
})();