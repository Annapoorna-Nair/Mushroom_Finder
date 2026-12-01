
    function getRequiredElement(selector) {
        const element = document.querySelector(selector);
    if (!element) {
            throw new Error(`Required search element ${selector} was not found.`);
        }
    return element;
    }

    const searchInput = getRequiredElement('#mushroomSearchInput');
    const regionFilter = getRequiredElement('#regionFilter');
    const seasonFilter = getRequiredElement('#seasonFilter');
    const cards = document.querySelectorAll('.mushroom-card');
    const noResultsMsg = getRequiredElement('#noResultsMessage');

    function normalizedValues(value) {
        return value.split(',')
            .map(item => item.trim().toLowerCase())
    .filter(Boolean);
    }

    function filterMushrooms() {
        const query = searchInput.value.toLowerCase().trim();
    const selectedRegion = regionFilter.value.toLowerCase();
    const selectedSeason = seasonFilter.value.toLowerCase();

    let visibleCount = 0;

        cards.forEach(card => {
            const name = (card.dataset.name || '').toLowerCase();
    const regions = normalizedValues(card.dataset.region || '');
    const seasons = normalizedValues(card.dataset.season || '');

    const matchesName = name.includes(query);
    const matchesRegion = !selectedRegion || regions.includes(selectedRegion);
    const matchesSeason = !selectedSeason || seasons.includes(selectedSeason);
    const matches = matchesName && matchesRegion && matchesSeason;

    card.hidden = !matches;
    card.style.display = matches ? '' : 'none';
    if (matches) {
        visibleCount++;
            }
        });

    noResultsMsg.hidden = visibleCount !== 0;
    }

    searchInput.addEventListener('input', filterMushrooms);
    regionFilter.addEventListener('change', filterMushrooms);
    seasonFilter.addEventListener('change', filterMushrooms);
    filterMushrooms();

