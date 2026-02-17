function scrollProjects(direction) {
    const track = document.getElementById('projectsScrollTrack');
    if (!track) return;
    
    // Scroll by one card width (380px) plus gap (24px)
    const scrollAmount = 404;
    
    if (direction === 'left') {
        track.scrollBy({
            left: -scrollAmount,
            behavior: 'smooth'
        });
    } else {
        track.scrollBy({
            left: scrollAmount,
            behavior: 'smooth'
        });
    }
}

// Sidebar toggle and logo spinner behavior
(function() {
    const sidebar = document.querySelector('.sidebar');
    const mainContent = document.querySelector('.main-content');

    // create toggle button
    const toggleBtn = document.createElement('button');
    toggleBtn.className = 'sidebar-toggle';
    toggleBtn.setAttribute('aria-label', 'Toggle sidebar');
    toggleBtn.setAttribute('aria-expanded', 'true');
    toggleBtn.innerHTML = '<i class="bi bi-chevron-double-left"></i>';
    document.body.appendChild(toggleBtn);

    // Initialize collapsed state from body class
    let collapsed = document.body.classList.contains('sidebar-collapsed');
    updateToggleUI();

    function updateToggleUI() {
        if (collapsed) {
            document.body.classList.add('sidebar-collapsed');
            toggleBtn.setAttribute('aria-expanded', 'false');
            toggleBtn.innerHTML = '<i class="bi bi-chevron-double-right"></i>';
        } else {
            document.body.classList.remove('sidebar-collapsed');
            toggleBtn.setAttribute('aria-expanded', 'true');
            toggleBtn.innerHTML = '<i class="bi bi-chevron-double-left"></i>';
        }
    }

    toggleBtn.addEventListener('click', function() {
        collapsed = !collapsed;
        updateToggleUI();
    });

    // Logo hover spinner with inertia and smooth settle
    const logo = document.getElementById('sidebarLogo');
    if (!logo) return;

    // Duration values in seconds
    const MIN_DURATION = 0.12;   // fastest spin (s)
    const BASE_DURATION = 0.9;   // spin while hovering initially (s)
    const MAX_DURATION = 1.8;    // slowest spin before stopping (s)
    const DECEL_TIME = 2000;     // ms to decelerate to stop

    let isHovering = false;
    let isSpinning = false;      // true while spin animation present
    let decelHandle = null;
    let decelStart = null;
    let decelStartDuration = null;
    let lastLeaveTime = 0;

    // helper to set CSS variable for duration
    function setLogoDuration(s) {
        logo.style.setProperty('--logo-spin-duration', `${s}s`);
    }

    // helper: get current rotation degrees from computed transform matrix
    function getRotationDegrees(el) {
        const st = window.getComputedStyle(el);
        const tr = st.getPropertyValue('transform');
        if (!tr || tr === 'none') return 0;
        const values = tr.split('(')[1].split(')')[0].split(',');
        const a = parseFloat(values[0]);
        const b = parseFloat(values[1]);
        const angle = Math.atan2(b, a) * (180 / Math.PI);
        return angle;
    }

    function startSpin(initialDuration = BASE_DURATION) {
        // Cancel any running deceleration
        if (decelHandle) {
            cancelAnimationFrame(decelHandle);
            decelHandle = null;
        }
        // ensure no lingering transform transition
        logo.style.transition = logo.style.transition ? logo.style.transition.replace(/transform[^;]+;?/, '') : logo.style.transition;
        setLogoDuration(initialDuration);
        if (!logo.classList.contains('spin-hover')) logo.classList.add('spin-hover');
        isSpinning = true;
    }

    function finishDecelerationAndSettle() {
        // Compute current rotation while animation is still active
        const angle = getRotationDegrees(logo);
        // Lock current rotation via inline transform
        logo.style.transform = `rotate(${angle}deg)`;
        // Remove the continuous animation class so it no longer updates transform
        logo.classList.remove('spin-hover');

        // Force a reflow so the browser acknowledges the inline transform
        // eslint-disable-next-line no-unused-expressions
        logo.offsetHeight;

        // Smoothly transition back to 0deg (original position)
        const prevTransition = logo.style.transition || '';
        const ease = 'transform 600ms cubic-bezier(0.22,0.9,0.36,1)';
        // Preserve other transition properties (filter/box-shadow) by appending
        logo.style.transition = prevTransition ? prevTransition + ' ' + ease : ease;

        // start transition to 0deg on next frame
        requestAnimationFrame(() => {
            logo.style.transform = 'rotate(0deg)';
        });

        // cleanup after transition
        const onTransEnd = (e) => {
            if (e.propertyName === 'transform') {
                // remove transform and restore previous transition (remove only our ease if appended)
                logo.style.transform = '';
                // try to remove our ease from transition string
                logo.style.transition = prevTransition;
                logo.removeEventListener('transitionend', onTransEnd);
            }
        };
        logo.addEventListener('transitionend', onTransEnd);

        isSpinning = false;
        decelHandle = null;
    }

    function beginDeceleration() {
        // If already decelerating, don't start another
        if (decelHandle) return;
        decelStart = performance.now();
        // capture current computed duration
        const current = parseFloat(getComputedStyle(logo).getPropertyValue('--logo-spin-duration')) || BASE_DURATION;
        decelStartDuration = current;

        function step(now) {
            const t = now - decelStart;
            const progress = Math.min(t / DECEL_TIME, 1);
            const newDuration = decelStartDuration + (MAX_DURATION - decelStartDuration) * progress;
            setLogoDuration(newDuration);
            if (progress < 1) {
                decelHandle = requestAnimationFrame(step);
            } else {
                // finished decelerating; smoothly settle back to original rotation
                finishDecelerationAndSettle();
            }
        }

        decelHandle = requestAnimationFrame(step);
    }

    logo.addEventListener('mouseenter', (e) => {
        // If logo is currently decelerating (we left recently and it is still spinning), accelerate
        const timeSinceLeave = Date.now() - lastLeaveTime;
        const REENTER_WINDOW = DECEL_TIME; // within decel period

        if (isSpinning && timeSinceLeave > 0 && timeSinceLeave < REENTER_WINDOW) {
            // accelerate to faster spin on re-enter
            startSpin(MIN_DURATION);
        } else {
            // fresh hover -> start at base speed
            startSpin(BASE_DURATION);
        }

        isHovering = true;
    });

    // Do not change speed on mousemove while hovering (prevents spazz)
    // Instead, detect only quick re-entries to accelerate.

    logo.addEventListener('mouseleave', () => {
        isHovering = false;
        lastLeaveTime = Date.now();
        // start deceleration to MAX_DURATION and then settle
        beginDeceleration();
    });

})();

// Mobile Navigation Scroll Indicators
// Shows fade gradients when nav menu is scrollable
(function() {
    function initMobileNavScroll() {
        const navMenu = document.querySelector('.nav-menu');
        const navList = document.querySelector('.nav-menu ul');
        
        if (!navMenu || !navList) return;
        
        function updateScrollIndicators() {
            // Only apply on mobile
            if (window.innerWidth > 768) {
                navMenu.classList.remove('has-overflow', 'scrolled-start', 'scrolled-end');
                return;
            }
            
            const hasOverflow = navList.scrollWidth > navList.clientWidth;
            const scrollLeft = navList.scrollLeft;
            const maxScroll = navList.scrollWidth - navList.clientWidth;
            
            navMenu.classList.toggle('has-overflow', hasOverflow);
            navMenu.classList.toggle('scrolled-start', scrollLeft > 10);
            navMenu.classList.toggle('scrolled-end', scrollLeft >= maxScroll - 10);
        }
        
        // Update on scroll
        navList.addEventListener('scroll', updateScrollIndicators, { passive: true });
        
        // Update on resize
        window.addEventListener('resize', updateScrollIndicators, { passive: true });
        
        // Initial check
        updateScrollIndicators();
        
        // Re-check after fonts load
        if (document.fonts && document.fonts.ready) {
            document.fonts.ready.then(updateScrollIndicators);
        }
    }
    
    // Initialize when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initMobileNavScroll);
    } else {
        initMobileNavScroll();
    }
})();

// Social Icons Touch Support
// Improves hover effects for touch devices
(function() {
    function initSocialIconsTouch() {
        const container = document.getElementById('socialIconsContainer');
        if (!container) return;
        
        const links = container.querySelectorAll('.social-icon-link');
        
        // Detect touch device
        const isTouchDevice = 'ontouchstart' in window || navigator.maxTouchPoints > 0;
        
        if (isTouchDevice) {
            links.forEach(link => {
                // On touch, briefly show hover state then navigate
                link.addEventListener('touchstart', function() {
                    this.classList.add('hovered');
                }, { passive: true });
                
                link.addEventListener('touchend', function() {
                    // Keep hover effect briefly for visual feedback
                    setTimeout(() => {
                        this.classList.remove('hovered');
                    }, 150);
                }, { passive: true });
            });
        } else {
            // Mouse devices - use mouseenter/mouseleave
            links.forEach(link => {
                link.addEventListener('mouseenter', function() {
                    this.classList.add('hovered');
                });
                
                link.addEventListener('mouseleave', function() {
                    this.classList.remove('hovered');
                });
            });
        }
    }
    
    // Initialize when DOM is ready
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initSocialIconsTouch);
        } else {
            initSocialIconsTouch();
        }
    })();

    // ASCII Logo Toggle (LDM - Low Detail Mode)
    // Controls visibility of the ASCII text effect on the home page
    // Features: scattered dissolve out, hacker-text reveal in
    (function() {
        const STORAGE_KEY = 'ascii-logo-enabled';
        const MOBILE_BREAKPOINT = 768;
        const WELCOME_STRING = 'Welcome to zaynedoc.dev';
        const GLITCH_CHARS = '$%#&@!?*^~<>{}[]|/\\+=';
        const GLITCH_ITERATIONS = 6;      // random chars before settling
        const GLITCH_INTERVAL_MS = 40;     // speed of each glitch tick
        const DISSOLVE_DURATION_MS = 900;  // total dissolve sweep time

        let asciiToggle = null;
        let isManualOverride = false;
        let wasAutoDisabled = false;
        let isTransitioning = false;       // lock to prevent rapid toggling

        function isEnabled() {
            const stored = localStorage.getItem(STORAGE_KEY);
            return stored === null ? true : stored === 'true';
        }

        // ---- Hacker text reveal effect ----
        function hackerTextReveal(container, text, onComplete) {
            container.style.display = '';
            container.innerHTML = '';

            // Build placeholder spans — start empty so chars appear one by one
            const chars = [];
            for (let i = 0; i < text.length; i++) {
                const span = document.createElement('span');
                span.className = 'hacker-char';
                span.textContent = '';
                container.appendChild(span);
                chars.push({ span: span, target: text[i], remaining: GLITCH_ITERATIONS, done: false });
            }

            let cursor = 0; // leftmost char that hasn't started yet

            const tick = setInterval(function() {
                // Start 2-3 new chars per tick for a left-to-right sweep
                var startPerTick = 2;
                for (let s = 0; s < startPerTick && cursor < chars.length; s++, cursor++) {
                    chars[cursor].started = true;
                }

                let allDone = true;
                for (let i = 0; i < chars.length; i++) {
                    const c = chars[i];
                    if (c.done) continue;
                    allDone = false;
                    if (!c.started) continue;

                    if (c.remaining > 0) {
                        // Show a random glitch character
                        c.span.textContent = GLITCH_CHARS[Math.floor(Math.random() * GLITCH_CHARS.length)];
                        c.span.classList.add('glitch');
                        c.remaining--;
                    } else {
                        // Settle to final character
                        c.span.textContent = c.target === ' ' ? '\u00A0' : c.target;
                        c.span.classList.remove('glitch');
                        c.done = true;
                    }
                }

                if (allDone) {
                    clearInterval(tick);
                    if (onComplete) onComplete();
                }
            }, GLITCH_INTERVAL_MS);
        }

        // ---- Hacker text un-reveal (reverse: chars glitch then vanish left-to-right) ----
        function hackerTextDissolve(container, onComplete) {
            const spans = container.querySelectorAll('.hacker-char');
            if (!spans.length) {
                container.style.display = 'none';
                if (onComplete) onComplete();
                return;
            }

            const count = spans.length;
            const glitchRounds = Math.floor(GLITCH_ITERATIONS * 0.6);
            // Track state per char: 0 = waiting, 1..glitchRounds = glitching, -1 = cleared
            const state = new Array(count).fill(0);
            let cursor = 0; // next char to start glitching (left-to-right)

            const tick = setInterval(function() {
                // Start a few new chars per tick
                for (let s = 0; s < 2 && cursor < count; s++, cursor++) {
                    state[cursor] = glitchRounds;
                }

                let allDone = true;
                for (let i = 0; i < count; i++) {
                    if (state[i] === -1) continue; // already cleared
                    if (state[i] === 0) { allDone = false; continue; } // waiting
                    allDone = false;
                    if (state[i] > 1) {
                        spans[i].textContent = GLITCH_CHARS[Math.floor(Math.random() * GLITCH_CHARS.length)];
                        spans[i].classList.add('glitch');
                        state[i]--;
                    } else {
                        // Final tick — clear character
                        spans[i].textContent = '\u00A0';
                        spans[i].classList.remove('glitch');
                        state[i] = -1;
                    }
                }

                if (allDone) {
                    clearInterval(tick);
                    container.style.display = 'none';
                    container.innerHTML = '';
                    if (onComplete) onComplete();
                }
            }, GLITCH_INTERVAL_MS);
        }

        // ---- ASCII dissolve: container-level left-to-right sweep ----
        // Note: individual span manipulation is impossible because asciify()
        // overwrites pre.innerHTML every animation frame.
        function dissolveASCII(asciiContainer, onComplete) {
            asciiContainer.classList.add('dissolving');

            // Wait for the CSS animation to finish, then hide
            setTimeout(function() {
                asciiContainer.style.display = 'none';
                asciiContainer.classList.remove('dissolving');
                if (onComplete) onComplete();
            }, DISSOLVE_DURATION_MS);
        }

        // ---- Re-appear ASCII with reverse animation ----
        function showASCII(asciiContainer) {
            asciiContainer.classList.remove('ascii-disabled', 'dissolving');
            asciiContainer.style.display = '';
            asciiContainer.classList.add('appearing');

            setTimeout(function() {
                asciiContainer.classList.remove('appearing');
            }, 700);
        }

        // ---- Main toggle function ----
        function setEnabled(enabled, isAuto) {
            if (!isAuto) {
                isManualOverride = true;
                localStorage.setItem(STORAGE_KEY, enabled.toString());
            }

            if (asciiToggle) {
                asciiToggle.checked = enabled;
            }

            window.asciiLogoEnabled = enabled;

            var asciiContainer = document.getElementById('ascii-text-container');
            var welcomeTextEl = document.getElementById('welcomeText');
            var welcomeContainer = document.getElementById('welcome-text-container');

            // If elements don't exist (not on home page), just store preference
            if (!asciiContainer) return;

            // Instant apply on page load (no animation) or during auto mobile toggle
            if (isAuto || !document.hasFocus || !document.hasFocus()) {
                if (enabled) {
                    asciiContainer.style.display = '';
                    asciiContainer.classList.remove('ascii-disabled');
                    if (welcomeContainer) welcomeContainer.style.display = 'none';
                    if (welcomeTextEl) welcomeTextEl.innerHTML = '';
                } else {
                    asciiContainer.style.display = 'none';
                    asciiContainer.classList.add('ascii-disabled');
                    // Show welcome text immediately without animation
                    if (welcomeContainer && welcomeTextEl) {
                        welcomeContainer.style.display = '';
                        welcomeTextEl.textContent = WELCOME_STRING;
                    }
                }
                return;
            }

            // Prevent rapid toggling during transitions
            if (isTransitioning) return;
            isTransitioning = true;

            if (!enabled) {
                // Toggle OFF: dissolve ASCII, then hacker-text reveal welcome
                dissolveASCII(asciiContainer, function() {
                    asciiContainer.classList.add('ascii-disabled');
                    if (welcomeContainer && welcomeTextEl) {
                        hackerTextReveal(welcomeTextEl, WELCOME_STRING, function() {
                            isTransitioning = false;
                        });
                        welcomeContainer.style.display = '';
                    } else {
                        isTransitioning = false;
                    }
                });
            } else {
                // Toggle ON: hacker-text dissolve welcome, then show ASCII
                if (welcomeContainer && welcomeTextEl && welcomeContainer.style.display !== 'none') {
                    hackerTextDissolve(welcomeTextEl, function() {
                        welcomeContainer.style.display = 'none';
                        showASCII(asciiContainer);
                        isTransitioning = false;
                    });
                } else {
                    if (welcomeContainer) welcomeContainer.style.display = 'none';
                    showASCII(asciiContainer);
                    isTransitioning = false;
                }
            }
        }

        function checkMobileAutoDisable() {
            var isMobile = window.innerWidth <= MOBILE_BREAKPOINT;

            if (isMobile && !isManualOverride) {
                if (!wasAutoDisabled) {
                    wasAutoDisabled = true;
                    setEnabled(false, true);
                }
            } else if (!isMobile && wasAutoDisabled && !isManualOverride) {
                wasAutoDisabled = false;
                setEnabled(isEnabled(), true);
            }
        }

        function initASCIIToggle() {
            asciiToggle = document.getElementById('asciiToggle');

            if (asciiToggle) {
                var enabled = isEnabled();
                asciiToggle.checked = enabled;
                setEnabled(enabled, true); // initial apply without animation

                asciiToggle.addEventListener('change', function() {
                    setEnabled(this.checked);
                });
            }

            checkMobileAutoDisable();
            window.addEventListener('resize', checkMobileAutoDisable, { passive: true });
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initASCIIToggle);
        } else {
            initASCIIToggle();
        }

        window.setASCIILogoEnabled = setEnabled;
        window.isASCIILogoEnabled = isEnabled;
    })();

    // Cursor FX Toggle
    // Controls the dithered proximity hover effect on the background squares canvas
    (function() {
        const STORAGE_KEY = 'cursor-fx-enabled';

        let cursorFxToggle = null;

        function isEnabled() {
            const stored = localStorage.getItem(STORAGE_KEY);
            return stored === null ? true : stored === 'true';
        }

        function setEnabled(enabled) {
            localStorage.setItem(STORAGE_KEY, enabled.toString());

            if (cursorFxToggle) {
                cursorFxToggle.checked = enabled;
            }

            // Access the squares background instance
            const result = window.squaresBackgroundResult;
            if (!result || !result.instance) return;

            const inst = result.instance;
            inst.cursorFxEnabled = enabled;

            if (enabled) {
                // Re-attach mouse listeners (only on desktop)
                if (!inst.isMobile) {
                    document.addEventListener('mousemove', inst.handleMouseMove);
                    document.addEventListener('mouseleave', inst.handleMouseLeave);
                }
            } else {
                // Remove mouse listeners and clear hover state
                document.removeEventListener('mousemove', inst.handleMouseMove);
                document.removeEventListener('mouseleave', inst.handleMouseLeave);
                inst.hoveredSquare = null;
                inst.mousePosition = null;
            }
        }

        function initCursorFxToggle() {
            cursorFxToggle = document.getElementById('cursorFxToggle');

            if (cursorFxToggle) {
                const enabled = isEnabled();
                cursorFxToggle.checked = enabled;

                // Apply initial state after a short delay so squares-background has initialized
                setTimeout(function() { setEnabled(enabled); }, 100);

                cursorFxToggle.addEventListener('change', function() {
                    setEnabled(this.checked);
                });
            }
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', initCursorFxToggle);
        } else {
            initCursorFxToggle();
        }

        window.setCursorFxEnabled = setEnabled;
        window.isCursorFxEnabled = isEnabled;
    })();
