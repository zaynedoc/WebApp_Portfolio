/**
 * Collapsible Section - Accordion behavior with smooth fade animations
 * 
 * Features:
 * - Click header to expand/collapse content
 * - Auto-collapses other sections when one opens (accordion mode)
 * - Smooth opacity fade + height transition
 * - Chevron rotation indicator
 */

(function () {
    'use strict';

    class CollapsibleSection {
        constructor(container, options = {}) {
            this.container = container;
            this.header = container.querySelector('.collapsible-header');
            this.content = container.querySelector('.collapsible-content');
            this.icon = container.querySelector('.collapsible-icon');
            
            this.options = {
                accordionGroup: options.accordionGroup || null,
                animationDuration: options.animationDuration || 400,
                defaultOpen: options.defaultOpen || false
            };
            
            this.isOpen = this.options.defaultOpen;
            this.isAnimating = false;
            
            this.handleClick = this.handleClick.bind(this);
        }
        
        init() {
            if (!this.header || !this.content) return;
            
            // Set initial state
            if (this.isOpen) {
                this.container.classList.add('is-open');
                this.content.style.maxHeight = this.content.scrollHeight + 'px';
                this.content.style.opacity = '1';
            } else {
                this.content.style.maxHeight = '0';
                this.content.style.opacity = '0';
            }
            
            this.header.addEventListener('click', this.handleClick);
        }
        
        handleClick() {
            if (this.isAnimating) return;
            
            if (this.isOpen) {
                this.collapse();
            } else {
                // Collapse others in the same accordion group
                if (this.options.accordionGroup) {
                    const others = document.querySelectorAll(
                        `[data-accordion-group="${this.options.accordionGroup}"]`
                    );
                    others.forEach(other => {
                        if (other !== this.container && other._collapsible) {
                            other._collapsible.collapse();
                        }
                    });
                }
                this.expand();
            }
        }
        
        expand() {
            if (this.isOpen || this.isAnimating) return;
            this.isAnimating = true;
            
            this.container.classList.add('is-open');
            
            // First set height to allow measurement
            this.content.style.maxHeight = this.content.scrollHeight + 'px';
            
            // Fade in after a tiny delay for smoother effect
            requestAnimationFrame(() => {
                this.content.style.opacity = '1';
            });
            
            setTimeout(() => {
                this.isOpen = true;
                this.isAnimating = false;
                // Allow content to grow if needed
                this.content.style.maxHeight = 'none';
            }, this.options.animationDuration);
        }
        
        collapse() {
            if (!this.isOpen || this.isAnimating) return;
            this.isAnimating = true;
            
            // Set explicit height first for animation
            this.content.style.maxHeight = this.content.scrollHeight + 'px';
            
            // Force reflow
            this.content.offsetHeight;
            
            // Start collapse
            this.content.style.opacity = '0';
            this.content.style.maxHeight = '0';
            
            this.container.classList.remove('is-open');
            
            setTimeout(() => {
                this.isOpen = false;
                this.isAnimating = false;
            }, this.options.animationDuration);
        }
        
        dispose() {
            if (this.header) {
                this.header.removeEventListener('click', this.handleClick);
            }
        }
    }
    
    // Initialize all collapsible sections
    window.initCollapsibleSections = function (options = {}) {
        const containers = document.querySelectorAll('[data-collapsible]');
        const instances = [];
        
        containers.forEach((container, index) => {
            const accordionGroup = container.dataset.accordionGroup || null;
            const defaultOpen = container.dataset.defaultOpen === 'true' || 
                               (options.firstOpen && index === 0);
            
            const section = new CollapsibleSection(container, {
                accordionGroup,
                defaultOpen,
                animationDuration: options.animationDuration || 400
            });
            
            section.init();
            container._collapsible = section;
            instances.push(section);
        });
        
        return instances;
    };
})();
