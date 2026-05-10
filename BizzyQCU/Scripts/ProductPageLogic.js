document.addEventListener("DOMContentLoaded", function () {
    const searchInput = document.getElementById('productSearch');
    const categoryFilter = document.getElementById('categoryFilter');
    const popularityFilter = document.getElementById('popularityFilter');
    const noResults = document.getElementById('noResults');

    function filterEnterprises() {
        // 1. Capture current filter states
        const searchText = searchInput.value.toLowerCase().trim();
        const selectedCategory = categoryFilter.value.toLowerCase().trim();
        const selectedPopularity = popularityFilter.value.toLowerCase().trim();

        const cards = document.querySelectorAll('.product-card');
        let visibleCount = 0;

        cards.forEach(card => {
            // 2. Get all text within the card (includes Store Name and Enterprise Type from DB)
            const cardContent = card.innerText.toLowerCase();

            // 3. Logic: Identify what this enterprise is based on the text from database
            const isFood = cardContent.includes("food business");
            const isRetail = cardContent.includes("product retail");
            const isService = cardContent.includes("service"); // Matches "Service" or "Services"

            // 4. Search Filter
            const matchesSearch = cardContent.includes(searchText);

            // 5. Category Filter
            let matchesCategory = false;
            if (selectedCategory === "" || selectedCategory === "category") {
                matchesCategory = true;
            } else if (selectedCategory.includes("food") && isFood) {
                matchesCategory = true;
            } else if (selectedCategory.includes("retail") && isRetail) {
                matchesCategory = true;
            } else if (selectedCategory.includes("service") && isService) {
                matchesCategory = true;
            }

            // 6. Popularity Filter (Your custom logic)
            // Most Popular = Food Business & Service
            // Least Popular = Product Retail
            let matchesPopularity = false;
            if (selectedPopularity === "" || selectedPopularity === "most popular") {
                matchesPopularity = true;
            } else if (selectedPopularity === "high" && (isFood || isService)) {
                matchesPopularity = true;
            } else if (selectedPopularity === "low" && isRetail) {
                matchesPopularity = true;
            }

            // 7. Apply Visibility
            if (matchesSearch && matchesCategory && matchesPopularity) {
                card.style.display = "block";
                visibleCount++;
            } else {
                card.style.display = "none";
            }
        });

        // 8. Handle No Results
        if (noResults) {
            noResults.style.display = (visibleCount === 0) ? "block" : "none";
        }
    }

    // Event Listeners
    searchInput.addEventListener('input', filterEnterprises);
    categoryFilter.addEventListener('change', filterEnterprises);
    popularityFilter.addEventListener('change', filterEnterprises);

    // Initial check
    filterEnterprises();
});