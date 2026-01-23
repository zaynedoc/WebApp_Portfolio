/**
 * Tilted Card Hover Effect - Vanilla JavaScript version
 * Ported from React-bits TiltedCard component
 * Settings: rotateAmplitude = 30, scaleOnHover = 1, showMobileWarning = false, showTooltip = false, displayOverlayContent = false
 */

(function () {
    'use strict';

    class TiltedCard {
        constructor(container, options = {}) {
            this.container = container;
            this.image = container.querySelector('img');
            
            // Settings from component
            this.rotateAmplitude = options.rotateAmplitude !== undefined ? options.rotateAmplitude : 30;
            this.scaleOnHover = options.scaleOnHover !== undefined ? options.scaleOnHover : 1;
            this.showTooltip = options.showTooltip !== undefined ? options.showTooltip : false;
            this.captionText = options.captionText || '';
            
            // Spring animation values
            this.springConfig = {
                damping: 30,
                stiffness: 100,
                mass: 2
            };
            
            // Current values
            this.current = {
                rotateX: 0,
                rotateY: 0,
                scale: 1
            };
            
            // Target values
            this.target = {
                rotateX: 0,
                rotateY: 0,
                scale: 1
            };
            
            this.animationFrameId = null;
            this.isHovered = false;

            this.handleMouseMove = this.handleMouseMove.bind(this);
            this.handleMouseEnter = this.handleMouseEnter.bind(this);
            this.handleMouseLeave = this.handleMouseLeave.bind(this);
            this.animate = this.animate.bind(this);
        }

        init() {
            // Set up container styles
            this.container.style.perspective = '800px';
            this.container.style.transformStyle = 'preserve-3d';
            
            // Set up image styles
            if (this.image) {
                this.image.style.willChange = 'transform';
                this.image.style.transition = 'none';
                this.image.style.transformStyle = 'preserve-3d';
            }
            
            // Create tooltip if enabled
            if (this.showTooltip && this.captionText) {
                this.tooltip = document.createElement('div');
                this.tooltip.className = 'tilted-card-tooltip';
                this.tooltip.textContent = this.captionText;
                this.tooltip.style.cssText = `
                    pointer-events: none;
                    position: absolute;
                    left: 0;
                    top: 0;
                    border-radius: 4px;
                    background: white;
                    padding: 4px 10px;
                    font-size: 10px;
                    color: #2d2d2d;
                    opacity: 0;
                    z-index: 3;
                    transform: translate(0, 0);
                `;
                this.container.appendChild(this.tooltip);
            }
            
            this.container.addEventListener('mousemove', this.handleMouseMove);
            this.container.addEventListener('mouseenter', this.handleMouseEnter);
            this.container.addEventListener('mouseleave', this.handleMouseLeave);
            
            this.animate();
        }

        handleMouseMove(e) {
            if (!this.image) return;
            
            const rect = this.container.getBoundingClientRect();
            const offsetX = e.clientX - rect.left - rect.width / 2;
            const offsetY = e.clientY - rect.top - rect.height / 2;

            const rotationX = (offsetY / (rect.height / 2)) * -this.rotateAmplitude;
            const rotationY = (offsetX / (rect.width / 2)) * this.rotateAmplitude;

            this.target.rotateX = rotationX;
            this.target.rotateY = rotationY;
            
            if (this.tooltip) {
                const x = e.clientX - rect.left;
                const y = e.clientY - rect.top;
                this.tooltip.style.transform = `translate(${x + 10}px, ${y + 10}px)`;
            }
        }

        handleMouseEnter() {
            this.isHovered = true;
            this.target.scale = this.scaleOnHover;
            if (this.tooltip) {
                this.tooltip.style.opacity = '1';
            }
        }

        handleMouseLeave() {
            this.isHovered = false;
            this.target.rotateX = 0;
            this.target.rotateY = 0;
            this.target.scale = 1;
            if (this.tooltip) {
                this.tooltip.style.opacity = '0';
            }
        }

        // Simple spring physics simulation
        springStep(current, target, velocity = 0) {
            const { stiffness, damping, mass } = this.springConfig;
            const springForce = -stiffness * (current - target);
            const dampingForce = -damping * velocity;
            const acceleration = (springForce + dampingForce) / mass;
            const newVelocity = velocity + acceleration * 0.016; // ~60fps
            const newPosition = current + newVelocity * 0.016;
            return { position: newPosition, velocity: newVelocity };
        }

        animate() {
            // Smooth interpolation towards target
            const lerp = (start, end, factor) => start + (end - start) * factor;
            const factor = 0.1;
            
            this.current.rotateX = lerp(this.current.rotateX, this.target.rotateX, factor);
            this.current.rotateY = lerp(this.current.rotateY, this.target.rotateY, factor);
            this.current.scale = lerp(this.current.scale, this.target.scale, factor);
            
            if (this.image) {
                this.image.style.transform = `
                    perspective(800px)
                    rotateX(${this.current.rotateX}deg)
                    rotateY(${this.current.rotateY}deg)
                    scale(${this.current.scale})
                `;
            }
            
            this.animationFrameId = requestAnimationFrame(this.animate);
        }

        dispose() {
            this.container.removeEventListener('mousemove', this.handleMouseMove);
            this.container.removeEventListener('mouseenter', this.handleMouseEnter);
            this.container.removeEventListener('mouseleave', this.handleMouseLeave);
            if (this.animationFrameId) {
                cancelAnimationFrame(this.animationFrameId);
            }
            if (this.tooltip && this.tooltip.parentNode) {
                this.tooltip.parentNode.removeChild(this.tooltip);
            }
        }
    }

    // Initialize Tilted Card
    window.initTiltedCard = function (containerId, options = {}) {
        const container = document.getElementById(containerId);
        if (!container) return null;

        const defaults = {
            rotateAmplitude: 30,
            scaleOnHover: 1,
            showMobileWarning: false,
            showTooltip: false,
            displayOverlayContent: false,
            captionText: ''
        };

        const config = { ...defaults, ...options };
        const card = new TiltedCard(container, config);
        card.init();

        return {
            dispose: () => card.dispose(),
            instance: card
        };
    };
})();
