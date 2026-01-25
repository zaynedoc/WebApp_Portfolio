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
            
            // Fling physics state
            this.fling = {
                active: false,
                returning: false,
                // Position in 3D space (z is depth into screen)
                x: 0,
                y: 0,
                z: 0,
                // Velocities
                vx: 0,
                vy: 0,
                vz: 0,
                // Rotation (tumbling)
                rotX: 0,
                rotY: 0,
                rotZ: 0,
                vRotX: 0,
                vRotY: 0,
                vRotZ: 0,
                // Scale (shrinks with distance)
                scale: 1
            };
            
            // Physics constants
            this.physics = {
                gravity: 980,           // pixels/s² (downward pull)
                airResistance: 0.98,    // velocity damping per frame
                rotationDamping: 0.995, // rotation slows down
                groundLevel: 800,       // y position considered "fallen off"
                maxDistance: 1500       // z distance at which card disappears
            };

            this.handleMouseMove = this.handleMouseMove.bind(this);
            this.handleMouseEnter = this.handleMouseEnter.bind(this);
            this.handleMouseLeave = this.handleMouseLeave.bind(this);
            this.handleClick = this.handleClick.bind(this);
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
            this.container.addEventListener('click', this.handleClick);
            
            this.animate();
        }
        
        handleClick(e) {
            // Don't fling if already in motion
            if (this.fling.active) return;
            
            // Calculate click position relative to card center for directional fling
            const rect = this.container.getBoundingClientRect();
            const clickX = e.clientX - rect.left - rect.width / 2;
            const clickY = e.clientY - rect.top - rect.height / 2;
            
            // Start fling animation
            this.fling.active = true;
            this.fling.returning = false;
            
            // Reset position
            this.fling.x = 0;
            this.fling.y = 0;
            this.fling.z = 0;
            this.fling.scale = 1;
            
            // Initial velocities - throw upward and backward into the screen
            // Add some randomness and directional influence from click position
            const throwStrength = 1.2;
            this.fling.vx = (clickX * -0.5 + (Math.random() - 0.5) * 100) * throwStrength;
            this.fling.vy = (-400 - Math.random() * 200) * throwStrength; // Upward
            this.fling.vz = (300 + Math.random() * 150) * throwStrength;  // Into screen
            
            // Initial tumble - random spin based on where clicked
            this.fling.rotX = this.current.rotateX;
            this.fling.rotY = this.current.rotateY;
            this.fling.rotZ = 0;
            this.fling.vRotX = (Math.random() - 0.5) * 400 - clickY * 2;
            this.fling.vRotY = (Math.random() - 0.5) * 400 + clickX * 2;
            this.fling.vRotZ = (Math.random() - 0.5) * 300;
            
            // Add a subtle visual feedback
            this.container.style.cursor = 'default';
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
        const dt = 0.016; // ~60fps timestep
            
        // Handle fling physics
        if (this.fling.active) {
            this.animateFling(dt);
            this.animationFrameId = requestAnimationFrame(this.animate);
            return;
        }
            
        // Normal hover animation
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
        
            animateFling(dt) {
                const f = this.fling;
                const p = this.physics;
            
                if (!f.returning) {
                    // Apply gravity (pulls card down)
                    f.vy += p.gravity * dt;
                
                    // Apply air resistance
                    f.vx *= p.airResistance;
                    f.vy *= p.airResistance;
                    f.vz *= p.airResistance;
                
                    // Update position
                    f.x += f.vx * dt;
                    f.y += f.vy * dt;
                    f.z += f.vz * dt;
                
                    // Update rotation (tumbling)
                    f.vRotX *= p.rotationDamping;
                    f.vRotY *= p.rotationDamping;
                    f.vRotZ *= p.rotationDamping;
                    f.rotX += f.vRotX * dt;
                    f.rotY += f.vRotY * dt;
                    f.rotZ += f.vRotZ * dt;
                
                    // Scale shrinks as card moves into distance (perspective effect)
                    // Using a perspective-like formula: scale = 1 / (1 + z/distance)
                    const perspectiveDistance = 600;
                    f.scale = Math.max(0.05, perspectiveDistance / (perspectiveDistance + f.z));
                
                    // Check if card has "fallen off" or gone too far
                    if (f.y > p.groundLevel || f.z > p.maxDistance) {
                        // Start return animation
                        f.returning = true;
                        f.returnProgress = 0;
                        f.returnStart = {
                            x: f.x, y: f.y, z: f.z,
                            rotX: f.rotX, rotY: f.rotY, rotZ: f.rotZ,
                            scale: f.scale
                        };
                    }
                } else {
                    // Smooth return to original position
                    f.returnProgress += dt * 1.5; // Return speed
                
                    // Ease-out cubic for smooth deceleration
                    const t = Math.min(1, f.returnProgress);
                    const ease = 1 - Math.pow(1 - t, 3);
                
                    // Interpolate back to origin
                    f.x = f.returnStart.x * (1 - ease);
                    f.y = f.returnStart.y * (1 - ease);
                    f.z = f.returnStart.z * (1 - ease);
                    f.rotX = f.returnStart.rotX * (1 - ease);
                    f.rotY = f.returnStart.rotY * (1 - ease);
                    f.rotZ = f.returnStart.rotZ * (1 - ease);
                    f.scale = f.returnStart.scale + (1 - f.returnStart.scale) * ease;
                
                    if (t >= 1) {
                        // Animation complete, reset to normal state
                        this.resetFling();
                        this.container.style.cursor = 'pointer';
                        return;
                    }
                }
            
                // Apply fling transform to image
                if (this.image) {
                    // Combine fling transforms with perspective
                    const transform = `
                        perspective(800px)
                        translate3d(${f.x}px, ${f.y}px, ${-f.z}px)
                        rotateX(${f.rotX}deg)
                        rotateY(${f.rotY}deg)
                        rotateZ(${f.rotZ}deg)
                        scale(${f.scale})
                    `;
                    this.image.style.transform = transform;
                }
            }
        
            resetFling() {
                this.fling.active = false;
                this.fling.returning = false;
                this.fling.x = 0;
                this.fling.y = 0;
                this.fling.z = 0;
                this.fling.rotX = 0;
                this.fling.rotY = 0;
                this.fling.rotZ = 0;
                this.fling.scale = 1;
                // Reset current values for smooth transition back to hover behavior
                this.current.rotateX = 0;
                this.current.rotateY = 0;
                this.current.scale = 1;
            }

        dispose() {
            this.container.removeEventListener('mousemove', this.handleMouseMove);
            this.container.removeEventListener('mouseenter', this.handleMouseEnter);
            this.container.removeEventListener('mouseleave', this.handleMouseLeave);
            this.container.removeEventListener('click', this.handleClick);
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
    
    // Initialize multiple Tool Cards by data attribute
    window.initToolCards = function (options = {}) {
        const containers = document.querySelectorAll('[data-tool-card]');
        if (!containers.length) return [];
        
        const defaults = {
            rotateAmplitude: 20,  // Slightly less rotation for smaller cards
            scaleOnHover: 1.05,   // Subtle scale on hover
            showTooltip: false
        };
        
        const config = { ...defaults, ...options };
        const cards = [];
        
        containers.forEach((container) => {
            const card = new TiltedCard(container, config);
            card.init();
            cards.push({
                dispose: () => card.dispose(),
                instance: card
            });
        });
        
        return cards;
    };
})();
