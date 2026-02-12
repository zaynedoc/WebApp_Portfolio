/**
 * typewriter.js - Typing/deleting loop effect for hero subtitle
 *
 * Usage:
 *   initTypewriter('elementId', {
 *       phrases: ['Software Engineer', 'Student @ UCF', ...],
 *       typeSpeed: 100,
 *       deleteSpeed: 60,
 *       pauseAfterType: 1800,
 *       pauseAfterDelete: 400
 *   });
 */
(function () {
    'use strict';

    window.initTypewriter = function (elementId, options) {
        var el = document.getElementById(elementId);
        if (!el) return;

        var phrases = options.phrases || ['Hello World'];
        var typeSpeed = options.typeSpeed || 100;
        var deleteSpeed = options.deleteSpeed || 60;
        var pauseAfterType = options.pauseAfterType || 1800;
        var pauseAfterDelete = options.pauseAfterDelete || 400;

        var phraseIndex = 0;
        var charIndex = 0;
        var isDeleting = false;

        function tick() {
            var current = phrases[phraseIndex];

            if (!isDeleting) {
                // Typing
                charIndex++;
                el.textContent = current.substring(0, charIndex);

                if (charIndex === current.length) {
                    // Finished typing – pause then start deleting
                    isDeleting = true;
                    setTimeout(tick, pauseAfterType);
                    return;
                }
                setTimeout(tick, typeSpeed);
            } else {
                // Deleting
                charIndex--;
                el.textContent = current.substring(0, charIndex);

                if (charIndex === 0) {
                    // Finished deleting – move to next phrase
                    isDeleting = false;
                    phraseIndex = (phraseIndex + 1) % phrases.length;
                    setTimeout(tick, pauseAfterDelete);
                    return;
                }
                setTimeout(tick, deleteSpeed);
            }
        }

        tick();
    };
})();
