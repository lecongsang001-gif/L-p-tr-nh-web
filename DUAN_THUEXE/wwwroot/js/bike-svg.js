/* =====================================================================
   BIZBIKE - Xe máy SVG có vật lý đơn giản
   Dùng chung cho: trang chủ, preloader, thanh tiến trình, chân trang...
   Cách dùng:
       var bike = BizBike.create({ beam: true });
       host.appendChild(bike.el);
       bike.setScale(1.2);                 // px trên mỗi đơn vị SVG
       bike.tick(dtGiay, tocDoPxMoiGiay);  // gọi mỗi khung hình
   ===================================================================== */
(function (global) {
    'use strict';

    var NS = 'http://www.w3.org/2000/svg';
    var uid = 0;
    var RW = { x: 72, y: 138 };     // tâm bánh sau
    var FW = { x: 250, y: 138 };    // tâm bánh trước
    var R = 31;                     // bán kính lốp (đơn vị SVG)

    function clamp(v, a, b) { return v < a ? a : (v > b ? b : v); }

    // Bánh xe: lốp, gai lốp, vành, nan hoa, đĩa phanh, tâm
    function wheel(c) {
        var spokes = '';
        for (var i = 0; i < 5; i++) {
            var a = i * 72 * Math.PI / 180;
            spokes += 'M' + c.x + ' ' + c.y + 'L' + (c.x + Math.cos(a) * 20).toFixed(1) + ' ' + (c.y + Math.sin(a) * 20).toFixed(1);
        }
        return '' +
            '<g class="bz-wheel">' +
            '<circle cx="' + c.x + '" cy="' + c.y + '" r="31" fill="#0b0b0d"/>' +
            '<circle cx="' + c.x + '" cy="' + c.y + '" r="28" fill="none" stroke="#2b2b31" stroke-width="4.5" stroke-dasharray="5.2 4.1"/>' +
            '<circle cx="' + c.x + '" cy="' + c.y + '" r="21" fill="#17171b" stroke="#a7a9b3" stroke-width="2.6"/>' +
            '<path d="' + spokes + '" stroke="#cfd1d8" stroke-width="4.2" stroke-linecap="round" fill="none"/>' +
            '<circle cx="' + c.x + '" cy="' + c.y + '" r="11" fill="none" stroke="#d9bd75" stroke-width="1.8"/>' +
            '<circle cx="' + c.x + '" cy="' + c.y + '" r="5.5" fill="#dcdde3"/>' +
            '<circle cx="' + (c.x + 25) + '" cy="' + c.y + '" r="1.9" fill="#f0d68e"/>' +   // chấm phản quang để thấy bánh quay
            '</g>' +
            '<circle class="bz-wblur" cx="' + c.x + '" cy="' + c.y + '" r="21" fill="#8c8e99" opacity="0"/>';
    }

    function build(id, beam) {
        var gold = 'url(#' + id + 'g)', dark = 'url(#' + id + 'd)';
        return '' +
            '<svg class="bz-bike" xmlns="' + NS + '" viewBox="0 0 320 190" overflow="visible" aria-hidden="true" focusable="false">' +
            '<defs>' +
            '<linearGradient id="' + id + 'g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#f3dc96"/><stop offset=".5" stop-color="#cba85a"/><stop offset="1" stop-color="#8b6b2d"/></linearGradient>' +
            '<linearGradient id="' + id + 'd" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#45454d"/><stop offset="1" stop-color="#17171b"/></linearGradient>' +
            '<radialGradient id="' + id + 's"><stop offset="0" stop-color="#000" stop-opacity=".55"/><stop offset="1" stop-color="#000" stop-opacity="0"/></radialGradient>' +
            '<linearGradient id="' + id + 'b" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fff6cf" stop-opacity=".65"/><stop offset="1" stop-color="#fff6cf" stop-opacity="0"/></linearGradient>' +
            '<radialGradient id="' + id + 't"><stop offset="0" stop-color="#ff3b30" stop-opacity=".9"/><stop offset="1" stop-color="#ff3b30" stop-opacity="0"/></radialGradient>' +
            '</defs>' +

            // bóng đổ dưới đất
            '<ellipse class="bz-shadow" cx="160" cy="170" rx="138" ry="7" fill="url(#' + id + 's)"/>' +

            // bánh sau (đứng yên, chassis xoay quanh trục này khi bốc đầu)
            '<g class="bz-rw">' + wheel(RW) + '</g>' +

            '<g class="bz-chassis">' +

            // ống pô + khối máy + càng sau
            '<path d="M112 129L52 113" stroke="#8d919a" stroke-width="10" stroke-linecap="round"/>' +
            '<path d="M110 126L55 111" stroke="#dfe2e8" stroke-width="3" stroke-linecap="round"/>' +
            '<circle cx="49" cy="112" r="5.2" fill="#24242a"/>' +
            '<path d="M104 134L72 138" stroke="#2a2a30" stroke-width="9" stroke-linecap="round"/>' +
            '<rect x="96" y="112" width="42" height="30" rx="14" fill="' + dark + '"/>' +
            '<circle cx="118" cy="128" r="9" fill="none" stroke="#d9bd75" stroke-width="2"/>' +
            // giảm xóc sau
            '<path d="M96 92L90 130" stroke="#3a3a42" stroke-width="5" stroke-linecap="round"/>' +
            '<path d="M95 100L91 124" stroke="#e4c887" stroke-width="3.2" stroke-dasharray="2.4 2.2"/>' +

            // phần thân phía sau (che bánh sau)
            '<path d="M130 121L126 96C122 90 106 90 92 90L72 89C54 89 42 93 36 101C34 105 38 107 44 106C52 99 62 97 74 97C92 97 104 105 108 119Z" fill="' + gold + '"/>' +
            '<path d="M44 106C52 99 62 97 74 97C92 97 104 105 108 119" fill="none" stroke="#6d5222" stroke-opacity=".55" stroke-width="1.4"/>' +
            // đèn hậu
            '<ellipse class="bz-taillight-glow" cx="37" cy="97" rx="14" ry="10" fill="url(#' + id + 't)" opacity=".55"/>' +
            '<rect class="bz-taillight" x="33" y="93" width="9" height="6" rx="2" fill="#ff3b30"/>' +
            // yên
            '<path d="M58 77C70 72 102 72 128 75C135 76 136 82 129 85C108 91 82 89 62 88C55 86 54 80 58 77Z" fill="#1b1b1f"/>' +
            '<path d="M64 76C84 74 106 75 124 77" stroke="#3b3b43" stroke-width="1.6" fill="none"/>' +
            // tay dắt sau
            '<path d="M52 85L94 79" stroke="#b9bdc6" stroke-width="3" stroke-linecap="round"/>' +

            // sàn để chân
            '<rect x="126" y="115" width="76" height="9" rx="4" fill="#26262c"/>' +
            '<rect x="130" y="117" width="68" height="2" rx="1" fill="#d9bd75"/>' +

            // phuộc trước + bánh trước (nén/giãn theo lực)
            '<g class="bz-fork-upper"><path d="M224 58L238 104" stroke="#2b2b31" stroke-width="8" stroke-linecap="round"/></g>' +
            '<g class="bz-fork-lower">' +
            '<path d="M238 100L250 138" stroke="#cfd2d9" stroke-width="5" stroke-linecap="round"/>' +
            '<g class="bz-fw">' + wheel(FW) + '</g>' +
            '<path d="M213.5 125A38 38 0 0 1 277 111" fill="none" stroke="' + gold + '" stroke-width="6.5" stroke-linecap="round"/>' +
            '<path d="M238 128L250 138" stroke="#cfd2d9" stroke-width="5" stroke-linecap="round"/>' +
            '</g>' +

            // yếm trước (che chân) + đầu xe
            '<path d="M204 124C198 100 202 74 212 55C217 47 228 46 234 53C240 61 238 71 232 82L216 124Z" fill="' + gold + '"/>' +
            '<path d="M212 56C206 76 204 100 210 122" fill="none" stroke="#fff3c4" stroke-opacity=".5" stroke-width="2"/>' +
            '<path d="M221 49C236 42 254 49 256 62C256 71 245 75 232 73C223 70 219 58 221 49Z" fill="' + dark + '"/>' +
            '<ellipse class="bz-headlight" cx="248" cy="61" rx="9" ry="6" transform="rotate(18 248 61)" fill="#fff6d0"/>' +

            // cổ lái + ghi đông + gương
            '<path d="M222 56L214 42" stroke="#26262c" stroke-width="6" stroke-linecap="round"/>' +
            '<path d="M214 42L194 38" stroke="#26262c" stroke-width="5" stroke-linecap="round"/>' +
            '<circle cx="193" cy="38" r="3.6" fill="#0e0e10"/>' +
            '<path d="M207 40L204 24" stroke="#9fa3ac" stroke-width="2" stroke-linecap="round"/>' +
            '<ellipse cx="203" cy="20" rx="7" ry="4.5" fill="#26262c" stroke="#9fa3ac" stroke-width="1.4"/>' +

            // người lái
            '<g class="bz-rider">' +
            '<path class="bz-scarf" d="M118 30C104 28 92 34 80 30" fill="none" stroke="#d9bd75" stroke-width="5" stroke-linecap="round"/>' +
            '<path d="M98 76L146 87" stroke="#2c3652" stroke-width="14" stroke-linecap="round"/>' +      // đùi
            '<path d="M146 87L173 111" stroke="#2c3652" stroke-width="11" stroke-linecap="round"/>' +    // cẳng chân
            '<path d="M171 114L187 114" stroke="#17171b" stroke-width="7" stroke-linecap="round"/>' +    // giày
            '<path d="M98 76L126 38" stroke="#f1ece0" stroke-width="22" stroke-linecap="round"/>' +      // thân
            '<path d="M104 70L124 43" stroke="#d9bd75" stroke-width="3" stroke-linecap="round" opacity=".9"/>' +
            '<path d="M125 41L157 57" stroke="#e5dfcf" stroke-width="9.5" stroke-linecap="round"/>' +    // cánh tay trên
            '<path d="M157 57L192 40" stroke="#e5dfcf" stroke-width="8.5" stroke-linecap="round"/>' +    // cẳng tay
            '<circle cx="193" cy="39" r="5" fill="#17171b"/>' +                                           // găng tay
            '<circle cx="137" cy="21" r="13.5" fill="#ffffff"/>' +                                        // mũ bảo hiểm
            '<path d="M138 11C152 11 152 29 140 30L138 24Z" fill="#17171b"/>' +                           // kính
            '<path d="M124 17C128 9 138 7 146 10" fill="none" stroke="#d9bd75" stroke-width="2.4" stroke-linecap="round"/>' +
            '</g>' +

            // chùm đèn pha
            (beam ? '<path class="bz-beam" d="M255 58L520 6L520 120Z" fill="url(#' + id + 'b)"/>' : '') +
            '</g>' +
            '</svg>';
    }

    function create(opts) {
        opts = opts || {};
        var id = 'bzb' + (++uid);
        var holder = document.createElement('div');
        holder.innerHTML = build(id, !!opts.beam);
        var el = holder.firstChild;

        var q = function (s) { return el.querySelector(s); };
        var rw = q('.bz-rw .bz-wheel'), fw = q('.bz-fw');
        var rBlur = el.querySelectorAll('.bz-wblur');
        var chassis = q('.bz-chassis'), rider = q('.bz-rider'), scarf = q('.bz-scarf');
        var forkLower = q('.bz-fork-lower'), forkUpper = q('.bz-fork-upper');
        var tail = q('.bz-taillight'), tailGlow = q('.bz-taillight-glow');
        var shadow = q('.bz-shadow'), beamEl = q('.bz-beam'), head = q('.bz-headlight');

        var st = {
            scale: opts.scale || 1, t: Math.random() * 10,
            angle: 0, pitch: 0, pitchV: 0, target: 0,
            lastSpeed: 0, acc: 0, brake: 0, bob: 0, riderBob: 0, lean: 0
        };

        var inst = {
            el: el,
            state: st,
            setScale: function (s) { st.scale = s; },
            // Bốc đầu: nâng bánh trước deg độ trong ms mili giây
            wheelie: function (deg, ms) {
                st.target = deg;
                setTimeout(function () { st.target = 0; }, ms || 1000);
            },
            // Toạ độ (đơn vị SVG) -> px trong khung xe, có tính cả độ nghiêng/nhún
            point: function (x, y) {
                var a = -st.pitch * Math.PI / 180, dx = x - RW.x, dy = y - RW.y;
                var rx = dx * Math.cos(a) - dy * Math.sin(a), ry = dx * Math.sin(a) + dy * Math.cos(a);
                return { x: (RW.x + rx) * st.scale, y: (RW.y + ry - st.bob) * st.scale };
            },
            tick: function (dt, speed) {
                dt = Math.min(dt, 0.05);
                st.t += dt;
                var t = st.t;

                // 1. Bánh quay: góc = quãng đường / bán kính  (khớp với mặt đường chạy)
                var omega = speed / (R * st.scale);                  // rad/s
                st.angle = (st.angle + omega * dt * 57.2958) % 360;
                var a = st.angle.toFixed(2);
                rw.setAttribute('transform', 'rotate(' + a + ' ' + RW.x + ' ' + RW.y + ')');
                fw.setAttribute('transform', 'rotate(' + a + ' ' + FW.x + ' ' + FW.y + ')');
                var blur = clamp((omega - 9) / 22, 0, 0.5).toFixed(3);
                rBlur[0].setAttribute('opacity', blur); rBlur[1].setAttribute('opacity', blur);

                // 2. Gia tốc (để biết đang tăng ga hay phanh)
                var acc = (speed - st.lastSpeed) / Math.max(dt, 0.001);
                st.lastSpeed = speed;
                st.acc += (acc - st.acc) * Math.min(1, dt * 6);

                // 3. Lò xo bốc đầu (hơi rung lại sau khi hạ xuống)
                st.pitchV += ((st.target - st.pitch) * 70 - st.pitchV * 9) * dt;
                st.pitch += st.pitchV * dt;

                // 4. Xóc đường + rung máy
                var vAmp = clamp(speed / (st.scale * 420), 0.2, 1.5);
                var bump = (Math.sin(t * 9.1) * 0.6 + Math.sin(t * 15.7 + 1) * 0.35 + Math.sin(t * 23.3) * 0.18) * vAmp
                    + Math.sin(t * 58) * 0.22;
                st.bob += (bump - st.bob) * Math.min(1, dt * 18);
                st.riderBob += (bump - st.riderBob) * Math.min(1, dt * 7);   // người lái nhún chậm hơn xe

                // 5. Phanh: đèn hậu sáng + phuộc nhún
                st.brake += (clamp(-st.acc / (900 * st.scale), 0, 1) - st.brake) * Math.min(1, dt * 10);

                chassis.setAttribute('transform', 'translate(0 ' + (-st.bob).toFixed(2) + ') rotate(' + (-st.pitch).toFixed(2) + ' ' + RW.x + ' ' + RW.y + ')');
                var fork = st.bob * 1.4 + st.brake * 6 - st.pitch * 0.3;          // + là nén, - là giãn
                forkLower.setAttribute('transform', 'translate(' + (-0.31 * fork).toFixed(2) + ' ' + (-0.95 * fork).toFixed(2) + ')');
                st.lean += ((clamp(-st.acc * 0.012 / st.scale, -7, 7) - st.pitch * 0.25) - st.lean) * Math.min(1, dt * 5);
                rider.setAttribute('transform', 'translate(0 ' + (-st.riderBob * 0.6).toFixed(2) + ') rotate(' + st.lean.toFixed(2) + ' 98 76)');

                // 6. Khăn bay theo gió
                var w = clamp(speed / (st.scale * 500), 0.3, 1.8), f = Math.sin(t * 14) * 3 * w, g = Math.sin(t * 11 + 1.2) * 4 * w;
                scarf.setAttribute('d', 'M118 30C108 ' + (28 + f).toFixed(1) + ' 98 ' + (36 + g).toFixed(1) + ' 86 ' + (30 + f).toFixed(1) + 'S70 ' + (34 + g).toFixed(1) + ' 62 ' + (30 - f).toFixed(1));

                // 7. Đèn hậu, bóng đổ, chùm sáng
                var tl = 0.6 + st.brake * 0.4;
                tail.setAttribute('opacity', tl.toFixed(2));
                tailGlow.setAttribute('opacity', (0.35 + st.brake * 0.65).toFixed(2));
                shadow.setAttribute('transform', 'translate(0 0) scale(1 ' + (1 - st.pitch * 0.004).toFixed(3) + ')');
                shadow.setAttribute('opacity', clamp(1 - st.pitch * 0.012, 0.4, 1).toFixed(2));
                if (beamEl) beamEl.setAttribute('opacity', (0.85 + Math.sin(t * 33) * 0.05).toFixed(2));
                head.setAttribute('opacity', (0.92 + Math.sin(t * 29) * 0.06).toFixed(2));
            }
        };
        return inst;
    }

    global.BizBike = { create: create, RADIUS: R };
})(window);