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