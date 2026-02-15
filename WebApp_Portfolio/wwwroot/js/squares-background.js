/**
 * Squares Background Component - Vanilla JavaScript version
 * Ported from React-bits Squares component with Dither effect integration
 * Settings: speed = 0.1, direction = "diagonal", borderColor = "#271E37", hoverFillColor = "#1c0529", squareSize = 53
 */

(function () {
    'use strict';

    // ============================================
    // PERLIN NOISE & DITHER UTILITIES
    // ============================================
    
    // Permutation table for Perlin noise
    const permutation = [];
    for (let i = 0; i < 256; i++) permutation[i] = i;
    for (let i = 255; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [permutation[i], permutation[j]] = [permutation[j], permutation[i]];
    }
    const perm = [...permutation, ...permutation];

    function fade(t) {
        return t * t * t * (t * (t * 6 - 15) + 10);
    }

    function lerp(a, b, t) {
        return a + t * (b - a);
    }

    function grad(hash, x, y) {
        const h = hash & 3;
        const u = h < 2 ? x : y;
        const v = h < 2 ? y : x;
        return ((h & 1) === 0 ? u : -u) + ((h & 2) === 0 ? v : -v);
    }

    function perlin(x, y) {
        const X = Math.floor(x) & 255;
        const Y = Math.floor(y) & 255;
        const xf = x - Math.floor(x);
        const yf = y - Math.floor(y);
        const u = fade(xf);
        const v = fade(yf);
        const aa = perm[perm[X] + Y];
        const ab = perm[perm[X] + Y + 1];
        const ba = perm[perm[X + 1] + Y];
        const bb = perm[perm[X + 1] + Y + 1];
        return lerp(
            lerp(grad(aa, xf, yf), grad(ba, xf - 1, yf), u),
            lerp(grad(ab, xf, yf - 1), grad(bb, xf - 1, yf - 1), u),
            v
        );
    }

    // Fractal Brownian Motion for organic noise patterns
    function fbm(x, y, octaves, frequency, amplitude) {
        let value = 0;
        let amp = 1;
        let freq = frequency;
        for (let i = 0; i < octaves; i++) {
            value += amp * Math.abs(perlin(x * freq, y * freq));
            freq *= 2;
            amp *= amplitude;
        }
        return value;
    }

    // Animated pattern using FBM
    function ditherPattern(x, y, time, waveSpeed, waveFrequency, waveAmplitude) {
        const p1x = x - time * waveSpeed;
        const p1y = y - time * waveSpeed;
        const fbm1 = fbm(p1x, p1y, 4, waveFrequency, waveAmplitude);
        return fbm(x + fbm1, y + fbm1, 4, waveFrequency, waveAmplitude);
    }

    // 8x8 Bayer matrix for ordered dithering
    const bayerMatrix8x8 = [
        0/64, 48/64, 12/64, 60/64,  3/64, 51/64, 15/64, 63/64,
        32/64, 16/64, 44/64, 28/64, 35/64, 19/64, 47/64, 31/64,
        8/64, 56/64,  4/64, 52/64, 11/64, 59/64,  7/64, 55/64,
        40/64, 24/64, 36/64, 20/64, 43/64, 27/64, 39/64, 23/64,
        2/64, 50/64, 14/64, 62/64,  1/64, 49/64, 13/64, 61/64,
        34/64, 18/64, 46/64, 30/64, 33/64, 17/64, 45/64, 29/64,
        10/64, 58/64,  6/64, 54/64,  9/64, 57/64,  5/64, 53/64,
        42/64, 26/64, 38/64, 22/64, 41/64, 25/64, 37/64, 21/64
    ];

    function getBayerThreshold(x, y) {
        const bx = Math.floor(x) % 8;
        const by = Math.floor(y) % 8;
        return bayerMatrix8x8[by * 8 + bx];
    }

    // Apply dithering to a value
    function dither(value, x, y, colorNum) {
        const threshold = getBayerThreshold(x, y) - 0.25;
        const step = 1.0 / (colorNum - 1);
        value += threshold * step;
        value = Math.max(0, Math.min(1, value - 0.2)); // bias
        return Math.floor(value * (colorNum - 1) + 0.5) / (colorNum - 1);
    }

    // ============================================
    // SQUARES BACKGROUND CLASS
    // ============================================

    class SquaresBackground {
        constructor(canvas, options = {}) {
            this.canvas = canvas;
            this.ctx = canvas.getContext('2d');
            
            // Default settings from component
            this.direction = options.direction || 'diagonal';
            this.speed = options.speed !== undefined ? options.speed : 0.1;
            this.borderColor = options.borderColor || '#271E37';
            this.squareSize = options.squareSize || 53;
            this.hoverFillColor = options.hoverFillColor || '#1c0529';
            
            this.gridOffset = { x: 0, y: 0 };
            this.hoveredSquare = null;
            this.mousePosition = null; // Track actual mouse position for proximity effect
            this.proximityRadius = options.proximityRadius || 2.5; // Radius in squares (5 squares diameter)
            this.animationFrameId = null;
            this.numSquaresX = 0;
            this.numSquaresY = 0;
            
            // Dither effect settings
            this.ditherTime = 0;
            this.waveSpeed = options.waveSpeed !== undefined ? options.waveSpeed : 0.1;
            this.waveFrequency = options.waveFrequency !== undefined ? options.waveFrequency : 0.9;
            this.waveAmplitude = options.waveAmplitude !== undefined ? options.waveAmplitude : 0.68;
            this.waveColor = options.waveColor || [0.5, 0, 0.6]; // RGB 0-1 range (purple)
            this.colorNum = options.colorNum !== undefined ? options.colorNum : 7.3;
            this.pixelSize = options.pixelSize !== undefined ? options.pixelSize : 2;

            // Mobile optimization
            this.mobileBreakpoint = options.mobileBreakpoint || 768;
            this.isMobile = window.innerWidth <= this.mobileBreakpoint;
            this.isPaused = false;
            this.cursorFxEnabled = true;  // Toggled by sidebar cursor FX switch

            this.handleMouseMove = this.handleMouseMove.bind(this);
            this.handleMouseLeave = this.handleMouseLeave.bind(this);
            this.resizeCanvas = this.resizeCanvas.bind(this);
            this.updateAnimation = this.updateAnimation.bind(this);
            this.checkMobileState = this.checkMobileState.bind(this);
        }

        init() {
            this.resizeCanvas();
            window.addEventListener('resize', this.resizeCanvas);
            window.addEventListener('resize', this.checkMobileState);
            
            // Only add mouse listeners on desktop
            if (!this.isMobile) {
                document.addEventListener('mousemove', this.handleMouseMove);
                document.addEventListener('mouseleave', this.handleMouseLeave);
            }
            
            this.animationFrameId = requestAnimationFrame(this.updateAnimation);
        }
        
        // Check if we've crossed the mobile breakpoint
        checkMobileState() {
            const wasMobile = this.isMobile;
            this.isMobile = window.innerWidth <= this.mobileBreakpoint;
            
            // Transitioned from desktop to mobile
            if (!wasMobile && this.isMobile) {
                document.removeEventListener('mousemove', this.handleMouseMove);
                document.removeEventListener('mouseleave', this.handleMouseLeave);
                this.hoveredSquare = null;
                this.mousePosition = null;
            }
            // Transitioned from mobile to desktop - only re-add if cursor FX is enabled
            else if (wasMobile && !this.isMobile && this.cursorFxEnabled) {
                document.addEventListener('mousemove', this.handleMouseMove);
                document.addEventListener('mouseleave', this.handleMouseLeave);
            }
        }

        resizeCanvas() {
            this.canvas.width = this.canvas.offsetWidth;
            this.canvas.height = this.canvas.offsetHeight;
            this.numSquaresX = Math.ceil(this.canvas.width / this.squareSize) + 1;
            this.numSquaresY = Math.ceil(this.canvas.height / this.squareSize) + 1;
        }

        // Draw dithered pattern within a single square
        drawDitheredSquare(squareX, squareY, intensity) {
            const ctx = this.ctx;
            const size = this.squareSize;
            const pixelSize = this.pixelSize;
            
            // Loop through pixels within the square
            for (let px = 0; px < size; px += pixelSize) {
                for (let py = 0; py < size; py += pixelSize) {
                    const worldX = squareX + px;
                    const worldY = squareY + py;
                    
                    // Normalize coordinates for pattern generation
                    const normX = worldX / this.canvas.width - 0.5;
                    const normY = worldY / this.canvas.height - 0.5;
                    
                    // Get the animated pattern value
                    let patternValue = ditherPattern(
                        normX * 4, normY * 4,
                        this.ditherTime,
                        this.waveSpeed,
                        this.waveFrequency,
                        this.waveAmplitude
                    );
                    
                    // Apply dithering
                    const ditheredValue = dither(patternValue, worldX / pixelSize, worldY / pixelSize, this.colorNum);
                    
                    // Calculate color with proximity-based intensity falloff
                    const r = Math.floor(this.waveColor[0] * ditheredValue * 255 * intensity);
                    const g = Math.floor(this.waveColor[1] * ditheredValue * 255 * intensity);
                    const b = Math.floor(this.waveColor[2] * ditheredValue * 255 * intensity);
                    
                    if (r > 0 || g > 0 || b > 0) {
                        ctx.fillStyle = `rgb(${r}, ${g}, ${b})`;
                        // Clamp to square boundary so the last pixel block doesn't bleed past the grid line
                        const drawW = Math.min(pixelSize, size - px);
                        const drawH = Math.min(pixelSize, size - py);
                        ctx.fillRect(squareX + px, squareY + py, drawW, drawH);
                    }
                }
            }
        }

        drawGrid() {
            if (!this.ctx) return;

            this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);

            const startX = Math.floor(this.gridOffset.x / this.squareSize) * this.squareSize;
            const startY = Math.floor(this.gridOffset.y / this.squareSize) * this.squareSize;

            for (let x = startX; x < this.canvas.width + this.squareSize; x += this.squareSize) {
                for (let y = startY; y < this.canvas.height + this.squareSize; y += this.squareSize) {
                    const squareX = x - (this.gridOffset.x % this.squareSize);
                    const squareY = y - (this.gridOffset.y % this.squareSize);

                    // Calculate proximity-based highlight with dither effect
                    if (this.mousePosition) {
                        const squareCenterX = squareX + this.squareSize / 2;
                        const squareCenterY = squareY + this.squareSize / 2;
                        
                        // Distance from mouse to square center in pixels
                        const dx = this.mousePosition.x - squareCenterX;
                        const dy = this.mousePosition.y - squareCenterY;
                        const distance = Math.sqrt(dx * dx + dy * dy);
                        
                        // Convert to "squares" distance and check if within proximity radius
                        const distanceInSquares = distance / this.squareSize;
                        
                        if (distanceInSquares < this.proximityRadius) {
                            // Normalized distance (0 at center, 1 at edge)
                            const normalizedDist = distanceInSquares / this.proximityRadius;
                            
                            // Smoothstep for gradual fade at edges (S-curve easing)
                            // This creates a gentle transition that blends with the background
                            const smoothed = normalizedDist * normalizedDist * (3 - 2 * normalizedDist);
                            const intensity = 1 - smoothed;
                            
                            // Apply additional cubic easing for even softer edges
                            const easedIntensity = intensity * intensity * intensity;
                            
                            // Draw dithered pattern inside this square with proximity falloff
                            this.drawDitheredSquare(squareX, squareY, easedIntensity);
                        }
                    }

                    this.ctx.strokeStyle = this.borderColor;
                    this.ctx.strokeRect(squareX, squareY, this.squareSize, this.squareSize);
                }
            }

            // Radial gradient vignette
            const gradient = this.ctx.createRadialGradient(
                this.canvas.width / 2,
                this.canvas.height / 2,
                0,
                this.canvas.width / 2,
                this.canvas.height / 2,
                Math.sqrt(this.canvas.width ** 2 + this.canvas.height ** 2) / 2
            );
            gradient.addColorStop(0, 'rgba(0, 0, 0, 0)');
            gradient.addColorStop(1, '#060010');

            this.ctx.fillStyle = gradient;
            this.ctx.fillRect(0, 0, this.canvas.width, this.canvas.height);
        }

        // Helper to convert hex color to rgba
        hexToRgba(hex, alpha) {
            const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
            if (result) {
                const r = parseInt(result[1], 16);
                const g = parseInt(result[2], 16);
                const b = parseInt(result[3], 16);
                return `rgba(${r}, ${g}, ${b}, ${alpha})`;
            }
            return hex;
        }

        updateAnimation() {
            const effectiveSpeed = Math.max(this.speed, 0.1);
            
            // Update dither animation time
            this.ditherTime += 0.016; // ~60fps increment
            
            switch (this.direction) {
                case 'right':
                    this.gridOffset.x = (this.gridOffset.x - effectiveSpeed + this.squareSize) % this.squareSize;
                    break;
                case 'left':
                    this.gridOffset.x = (this.gridOffset.x + effectiveSpeed + this.squareSize) % this.squareSize;
                    break;
                case 'up':
                    this.gridOffset.y = (this.gridOffset.y + effectiveSpeed + this.squareSize) % this.squareSize;
                    break;
                case 'down':
                    this.gridOffset.y = (this.gridOffset.y - effectiveSpeed + this.squareSize) % this.squareSize;
                    break;
                case 'diagonal':
                    this.gridOffset.x = (this.gridOffset.x - effectiveSpeed + this.squareSize) % this.squareSize;
                    this.gridOffset.y = (this.gridOffset.y - effectiveSpeed + this.squareSize) % this.squareSize;
                    break;
            }

            this.drawGrid();
            this.animationFrameId = requestAnimationFrame(this.updateAnimation);
        }

        handleMouseMove(event) {
            const rect = this.canvas.getBoundingClientRect();

            // Scale mouse coordinates from CSS space to canvas internal resolution
            // This corrects drift when getBoundingClientRect() size differs from canvas.width/height
            const scaleX = this.canvas.width / rect.width;
            const scaleY = this.canvas.height / rect.height;
            const mouseX = (event.clientX - rect.left) * scaleX;
            const mouseY = (event.clientY - rect.top) * scaleY;

            // Store actual mouse position for proximity effect
            this.mousePosition = { x: mouseX, y: mouseY };

            const startX = Math.floor(this.gridOffset.x / this.squareSize) * this.squareSize;
            const startY = Math.floor(this.gridOffset.y / this.squareSize) * this.squareSize;

            const hoveredSquareX = Math.floor((mouseX + this.gridOffset.x - startX) / this.squareSize);
            const hoveredSquareY = Math.floor((mouseY + this.gridOffset.y - startY) / this.squareSize);

            if (
                !this.hoveredSquare ||
                this.hoveredSquare.x !== hoveredSquareX ||
                this.hoveredSquare.y !== hoveredSquareY
            ) {
                this.hoveredSquare = { x: hoveredSquareX, y: hoveredSquareY };
            }
        }

        handleMouseLeave() {
            this.hoveredSquare = null;
            this.mousePosition = null;
        }

        dispose() {
            window.removeEventListener('resize', this.resizeCanvas);
            window.removeEventListener('resize', this.checkMobileState);
            document.removeEventListener('mousemove', this.handleMouseMove);
            document.removeEventListener('mouseleave', this.handleMouseLeave);
            if (this.animationFrameId) {
                cancelAnimationFrame(this.animationFrameId);
            }
        }
    }

    // Initialize Squares Background
    window.initSquaresBackground = function (canvasId, options = {}) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return null;

        const defaults = {
            speed: 0.1,
            squareSize: 53,
            direction: 'diagonal',
            borderColor: '#271E37',
            hoverFillColor: '#1c0529',
            proximityRadius: 5, // Radius in squares (5 squares diameter)
            // Dither effect settings
            waveSpeed: 0.1,
            waveFrequency: 0.5,
            waveAmplitude: 0.5,
            waveColor: [0.5, 0, 0.6], // RGB 0-1 range (purple)
            colorNum: 7.3,
            pixelSize: 4
        };

        const config = { ...defaults, ...options };
        const squares = new SquaresBackground(canvas, config);
        squares.init();

        return {
            dispose: () => squares.dispose(),
                    instance: squares,
                    getGridOffset: () => ({ ...squares.gridOffset }),
                    getSquareSize: () => squares.squareSize,
                    getBorderColor: () => squares.borderColor
                };
            };

            // ============================================
            // NAV CUTOUT CANVAS - Synced grid for "hole in paper" effect
            // ============================================
    
            class NavCutoutCanvas {
                constructor(canvas, mainSquaresInstance) {
                    this.canvas = canvas;
                    this.ctx = canvas.getContext('2d');
                    this.mainSquares = mainSquaresInstance;
                    this.animationFrameId = null;
                    this.isActive = false;
                    this.isHovered = false;
                    this.mousePosition = null;
                    this.glowIntensity = 0; // For smooth fade in/out
            
                    this.resizeCanvas = this.resizeCanvas.bind(this);
                    this.draw = this.draw.bind(this);
                    this.handleMouseEnter = this.handleMouseEnter.bind(this);
                    this.handleMouseLeave = this.handleMouseLeave.bind(this);
                    this.handleMouseMove = this.handleMouseMove.bind(this);
                }
        
                init() {
                    this.resizeCanvas();
                    window.addEventListener('resize', this.resizeCanvas);
            
                    // Add hover listeners to the parent nav link
                    const navLink = this.canvas.parentElement;
                    if (navLink) {
                        navLink.addEventListener('mouseenter', this.handleMouseEnter);
                        navLink.addEventListener('mouseleave', this.handleMouseLeave);
                        navLink.addEventListener('mousemove', this.handleMouseMove);
                    }
            
                    this.startAnimation();
                }
        
                handleMouseEnter() {
                    this.isHovered = true;
                }
        
                handleMouseLeave() {
                    this.isHovered = false;
                    this.mousePosition = null;
                }
        
                handleMouseMove(event) {
                    const rect = this.canvas.getBoundingClientRect();
                    this.mousePosition = {
                        x: event.clientX - rect.left,
                        y: event.clientY - rect.top
                    };
                }
        
                resizeCanvas() {
                    const rect = this.canvas.parentElement.getBoundingClientRect();
                    this.canvas.width = rect.width;
                    this.canvas.height = rect.height;
                }
        
                startAnimation() {
                    this.isActive = true;
                    this.draw();
                }
        
                stopAnimation() {
                    this.isActive = false;
                    if (this.animationFrameId) {
                        cancelAnimationFrame(this.animationFrameId);
                        this.animationFrameId = null;
                    }
                }
        
                draw() {
                    if (!this.isActive || !this.ctx || !this.mainSquares) return;
            
                    const squares = this.mainSquares;
                    const ctx = this.ctx;
                    const squareSize = squares.squareSize;
                    const borderColor = squares.borderColor;
                    const gridOffset = squares.gridOffset;
            
                // Smooth glow intensity transition
                    // Respect the cursor FX toggle — treat as not hovered when disabled
                    const fxEnabled = this.mainSquares.cursorFxEnabled !== false;
                    const targetIntensity = (this.isHovered && fxEnabled) ? 1 : 0;
                    this.glowIntensity += (targetIntensity - this.glowIntensity) * 0.15;
            
                    // Clear the canvas
                    ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
            
                    // Get the nav link's position relative to the viewport
                    const navRect = this.canvas.getBoundingClientRect();
            
                    // Calculate how the global grid would appear at this position
                    const offsetX = navRect.left + (gridOffset.x % squareSize);
                    const offsetY = navRect.top + (gridOffset.y % squareSize);
            
                    // Calculate starting position for grid lines within this canvas
                    const startX = -(offsetX % squareSize);
                    const startY = -(offsetY % squareSize);
            
                    // Draw hover glow effect on tiles if hovering
                    if (this.glowIntensity > 0.01 && this.mousePosition) {
                        const proximityRadius = 1.5; // Radius in squares for glow effect
                
                        // Draw glowing squares near the mouse
                        for (let x = startX; x < this.canvas.width + squareSize; x += squareSize) {
                            for (let y = startY; y < this.canvas.height + squareSize; y += squareSize) {
                                const squareCenterX = x + squareSize / 2;
                                const squareCenterY = y + squareSize / 2;
                        
                                const dx = this.mousePosition.x - squareCenterX;
                                const dy = this.mousePosition.y - squareCenterY;
                                const distance = Math.sqrt(dx * dx + dy * dy);
                                const distanceInSquares = distance / squareSize;
                        
                                if (distanceInSquares < proximityRadius) {
                                    const normalizedDist = distanceInSquares / proximityRadius;
                                    const smoothed = normalizedDist * normalizedDist * (3 - 2 * normalizedDist);
                                    const intensity = (1 - smoothed) * this.glowIntensity;
                            
                                    // Draw glowing fill for this square
                                    const alpha = intensity * 0.4;
                                ctx.fillStyle = `rgba(104, 0, 253, ${alpha})`;
                            ctx.fillRect(x, y, squareSize, squareSize);
                        }
                    }
                }
            }
            
            // Draw the grid lines
            ctx.strokeStyle = borderColor;
            ctx.lineWidth = 1;
            
            // Vertical lines
            for (let x = startX; x < this.canvas.width + squareSize; x += squareSize) {
                ctx.beginPath();
                ctx.moveTo(x, 0);
                ctx.lineTo(x, this.canvas.height);
                ctx.stroke();
            }
            
            // Horizontal lines
            for (let y = startY; y < this.canvas.height + squareSize; y += squareSize) {
                ctx.beginPath();
                ctx.moveTo(0, y);
                ctx.lineTo(this.canvas.width, y);
                ctx.stroke();
            }
            
            this.animationFrameId = requestAnimationFrame(this.draw);
        }
        
        dispose() {
            this.stopAnimation();
            window.removeEventListener('resize', this.resizeCanvas);
            
            const navLink = this.canvas.parentElement;
            if (navLink) {
                navLink.removeEventListener('mouseenter', this.handleMouseEnter);
                navLink.removeEventListener('mouseleave', this.handleMouseLeave);
                navLink.removeEventListener('mousemove', this.handleMouseMove);
            }
        }
    }
    
    // Initialize all nav cutout canvases
    window.initNavCutoutCanvases = function(mainSquaresResult) {
        if (!mainSquaresResult || !mainSquaresResult.instance) return [];
        
        const canvases = document.querySelectorAll('[data-nav-cutout]');
        const instances = [];
        
        canvases.forEach(canvas => {
            const cutout = new NavCutoutCanvas(canvas, mainSquaresResult.instance);
            cutout.init();
            instances.push(cutout);
        });
        
        return instances;
    };
})();
