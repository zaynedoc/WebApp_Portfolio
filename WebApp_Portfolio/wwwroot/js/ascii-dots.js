/*
 * ascii-dots.js - Animated ASCII braille dot background
 * Ported from React/TypeScript component to vanilla JS
 * 
 * Usage: initAsciiDots('canvasId', { backgroundColor, textColor, density, animationSpeed, removeWaveLine })
 */
(function () {
    'use strict';

    window.initAsciiDots = function (canvasId, options) {
        var canvas = document.getElementById(canvasId);
        if (!canvas) return;

        var container = canvas.parentElement;
        if (!container) return;

        var opts = Object.assign({
            backgroundColor: '#1a1025',
            textColor: '120, 90, 160',
            density: 1,
            animationSpeed: 0.75,
            removeWaveLine: true
        }, options || {});

        var CHARS = '\u2801\u2802\u2804\u2808\u2810\u2820\u2840\u2880\u2803\u2805\u2818\u2828\u280A\u280B\u280C\u280D\u280E\u280F\u2811\u2812\u2813\u2814\u2815\u2816\u2817\u2819\u281A\u281B\u281C\u281D\u281E\u281F\u2821\u2822\u2823\u2824\u2825\u2826\u2827\u2829\u282A\u282B\u282C\u282D\u282E\u282F\u2831\u2832\u2833\u2834\u2835\u2836\u2837\u2839\u283A\u283B\u283C\u283D\u283E\u283F';

        var mouse = { x: 0, y: 0, isDown: false };
        var time = 0;
        var animFrameId = null;
        var clickWaves = [];

        function resizeCanvas() {
            canvas.width = container.clientWidth;
            canvas.height = container.clientHeight;
        }

        function calculateGrid() {
            var baseCellSize = 16;
            var cellSize = baseCellSize / opts.density;
            var cols = Math.ceil(canvas.width / cellSize);
            var rows = Math.ceil(canvas.height / cellSize);
            return { cols: cols, rows: rows, cellSize: cellSize };
        }

        function getWaveValue(x, y, t) {
            var wave1 = Math.sin(x * 0.05 + t * 0.5) * Math.cos(y * 0.05 - t * 0.3);
            var wave2 = Math.sin((x + y) * 0.04 + t * 0.7) * 0.5;
            var wave3 = Math.cos(x * 0.06 - y * 0.06 + t * 0.4) * 0.3;
            return (wave1 + wave2 + wave3) / 2;
        }

        function getClickWaveInfluence(x, y, currentTime) {
            var totalInfluence = 0;
            for (var i = 0; i < clickWaves.length; i++) {
                var wave = clickWaves[i];
                var age = currentTime - wave.time;
                var maxAge = 5000;
                if (age < maxAge) {
                    var dx = x - wave.x;
                    var dy = y - wave.y;
                    var distance = Math.sqrt(dx * dx + dy * dy);
                    var waveRadius = (age / maxAge) * 500;
                    var waveWidth = 100;
                    if (Math.abs(distance - waveRadius) < waveWidth) {
                        var waveStrength = (1 - age / maxAge) * wave.intensity;
                        var proximityToWave = 1 - Math.abs(distance - waveRadius) / waveWidth;
                        totalInfluence += waveStrength * proximityToWave * Math.sin((distance - waveRadius) * 0.05);
                    }
                }
            }
            return totalInfluence;
        }

        function getMouseInfluence(x, y) {
            var dx = x - mouse.x;
            var dy = y - mouse.y;
            var distance = Math.sqrt(dx * dx + dy * dy);
            var maxDistance = 200;
            return Math.max(0, 1 - distance / maxDistance);
        }

        function animate() {
            var ctx = canvas.getContext('2d');
            if (!ctx) return;

            var currentTime = Date.now();
            time += opts.animationSpeed * 0.016;

            var grid = calculateGrid();

            ctx.fillStyle = opts.backgroundColor;
            ctx.fillRect(0, 0, canvas.width, canvas.height);

            ctx.font = grid.cellSize + 'px monospace';
            ctx.textAlign = 'center';
            ctx.textBaseline = 'middle';

            for (var row = 0; row < grid.rows; row++) {
                for (var col = 0; col < grid.cols; col++) {
                    var posX = col * grid.cellSize + grid.cellSize / 2;
                    var posY = row * grid.cellSize + grid.cellSize / 2;

                    var waveValue = getWaveValue(posX, posY, time);

                    var mouseInfluence = getMouseInfluence(posX, posY);
                    if (mouseInfluence > 0) {
                        waveValue += mouseInfluence * Math.sin(time * 3) * 0.5;
                    }

                    var clickInfluence = getClickWaveInfluence(posX, posY, currentTime);
                    waveValue += clickInfluence;

                    var normalizedValue = (waveValue + 1) / 2;

                    if (Math.abs(waveValue) > 0.15) {
                        var charIndex = Math.floor(normalizedValue * CHARS.length);
                        var ch = CHARS[Math.min(CHARS.length - 1, Math.max(0, charIndex))];
                        var opacity = Math.min(0.9, Math.max(0.3, 0.4 + normalizedValue * 0.5));

                        ctx.fillStyle = 'rgba(' + opts.textColor + ', ' + opacity + ')';
                        ctx.fillText(ch, posX, posY);
                    }
                }
            }

            if (!opts.removeWaveLine) {
                for (var i = 0; i < clickWaves.length; i++) {
                    var wave = clickWaves[i];
                    var age = currentTime - wave.time;
                    var maxAge = 5000;
                    if (age < maxAge) {
                        var progress = age / maxAge;
                        var radius = progress * 500;
                        var alpha = (1 - progress) * 0.2 * wave.intensity;
                        ctx.beginPath();
                        ctx.strokeStyle = 'rgba(' + opts.textColor + ', ' + alpha + ')';
                        ctx.lineWidth = 1;
                        ctx.arc(wave.x, wave.y, radius, 0, 2 * Math.PI);
                        ctx.stroke();
                    }
                }
            }

            // Clean up old click waves
            clickWaves = clickWaves.filter(function (w) { return currentTime - w.time < 5000; });

            animFrameId = requestAnimationFrame(animate);
        }

        function onMouseMove(e) {
            var rect = container.getBoundingClientRect();
            mouse.x = e.clientX - rect.left;
            mouse.y = e.clientY - rect.top;
        }

        function onMouseDown(e) {
            mouse.isDown = true;
            var rect = container.getBoundingClientRect();
            clickWaves.push({
                x: e.clientX - rect.left,
                y: e.clientY - rect.top,
                time: Date.now(),
                intensity: 2.5
            });
        }

        function onMouseUp() {
            mouse.isDown = false;
        }

        function onTouchStart(e) {
            if (e.touches.length > 0) {
                var rect = container.getBoundingClientRect();
                var touch = e.touches[0];
                mouse.x = touch.clientX - rect.left;
                mouse.y = touch.clientY - rect.top;
                clickWaves.push({
                    x: mouse.x,
                    y: mouse.y,
                    time: Date.now(),
                    intensity: 2.5
                });
            }
        }

        function onTouchMove(e) {
            if (e.touches.length > 0) {
                var rect = container.getBoundingClientRect();
                mouse.x = e.touches[0].clientX - rect.left;
                mouse.y = e.touches[0].clientY - rect.top;
            }
        }

        resizeCanvas();
        window.addEventListener('resize', resizeCanvas);
        container.addEventListener('mousemove', onMouseMove);
        container.addEventListener('mousedown', onMouseDown);
        container.addEventListener('mouseup', onMouseUp);
        container.addEventListener('touchstart', onTouchStart, { passive: true });
        container.addEventListener('touchmove', onTouchMove, { passive: true });

        animate();

        return {
            destroy: function () {
                if (animFrameId) cancelAnimationFrame(animFrameId);
                window.removeEventListener('resize', resizeCanvas);
                container.removeEventListener('mousemove', onMouseMove);
                container.removeEventListener('mousedown', onMouseDown);
                container.removeEventListener('mouseup', onMouseUp);
                container.removeEventListener('touchstart', onTouchStart);
                container.removeEventListener('touchmove', onTouchMove);
            }
        };
    };
})();
