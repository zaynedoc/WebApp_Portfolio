/**
 * Squares Background Component - Vanilla JavaScript version
 * Ported from React-bits Squares component
 * Settings: speed = 0.1, direction = "diagonal", borderColor = "#271E37", hoverFillColor = "#1c0529", squareSize = 53
 */

(function () {
    'use strict';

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

            this.handleMouseMove = this.handleMouseMove.bind(this);
            this.handleMouseLeave = this.handleMouseLeave.bind(this);
            this.resizeCanvas = this.resizeCanvas.bind(this);
            this.updateAnimation = this.updateAnimation.bind(this);
        }

        init() {
            this.resizeCanvas();
            window.addEventListener('resize', this.resizeCanvas);
            // Listen on document instead of canvas to work through overlaying content
            document.addEventListener('mousemove', this.handleMouseMove);
            document.addEventListener('mouseleave', this.handleMouseLeave);
            this.animationFrameId = requestAnimationFrame(this.updateAnimation);
        }

        resizeCanvas() {
            this.canvas.width = this.canvas.offsetWidth;
            this.canvas.height = this.canvas.offsetHeight;
            this.numSquaresX = Math.ceil(this.canvas.width / this.squareSize) + 1;
            this.numSquaresY = Math.ceil(this.canvas.height / this.squareSize) + 1;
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

                    // Calculate proximity-based highlight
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
                            // Calculate opacity based on distance (1 at center, 0 at edge)
                            const intensity = 1 - (distanceInSquares / this.proximityRadius);
                            // Apply easing for smoother falloff
                            const easedIntensity = intensity * intensity;
                            
                            // Use a bright purple glow color for visibility
                            const alpha = easedIntensity * 1.0; // Full alpha at center
                            this.ctx.fillStyle = `rgba(138, 43, 226, ${alpha * 0.6})`; // Bright purple glow
                            this.ctx.fillRect(squareX, squareY, this.squareSize, this.squareSize);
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
            const mouseX = event.clientX - rect.left;
            const mouseY = event.clientY - rect.top;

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
            proximityRadius: 2.5 // Radius in squares (5 squares diameter)
        };

        const config = { ...defaults, ...options };
        const squares = new SquaresBackground(canvas, config);
        squares.init();

        return {
            dispose: () => squares.dispose(),
            instance: squares
        };
    };
})();
