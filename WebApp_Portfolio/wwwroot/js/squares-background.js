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
            this.canvas.addEventListener('mousemove', this.handleMouseMove);
            this.canvas.addEventListener('mouseleave', this.handleMouseLeave);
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

                    if (
                        this.hoveredSquare &&
                        Math.floor((x - startX) / this.squareSize) === this.hoveredSquare.x &&
                        Math.floor((y - startY) / this.squareSize) === this.hoveredSquare.y
                    ) {
                        this.ctx.fillStyle = this.hoverFillColor;
                        this.ctx.fillRect(squareX, squareY, this.squareSize, this.squareSize);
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
        }

        dispose() {
            window.removeEventListener('resize', this.resizeCanvas);
            this.canvas.removeEventListener('mousemove', this.handleMouseMove);
            this.canvas.removeEventListener('mouseleave', this.handleMouseLeave);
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
            hoverFillColor: '#1c0529'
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
