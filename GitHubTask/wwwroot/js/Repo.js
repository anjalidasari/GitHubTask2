(() => {
    let minPageLoaded = 1;
    let maxPageLoaded = 1;
    let isLoading = false;
    const preloadOffset = 150;
    let currentSort = { column: "stars", order: "desc" };

    async function loadPage(page, direction) {
        if (isLoading || page < 1) return;

        isLoading = true;
        document.getElementById("loading").classList.remove("d-none");

        try {
            const response = await fetch(`/Home/LoadMore?page=${page}&sortBy=${currentSort.column}&sortOrder=${currentSort.order}`);
            if (response.status === 204) return; // No content

            const html = await response.text();
            if (html.trim().length > 0) {
                if (direction === "down") {
                    document.getElementById("repoBody").insertAdjacentHTML("beforeend", html);
                    maxPageLoaded = Math.max(maxPageLoaded, page);
                } else {
                    document.getElementById("repoBody").insertAdjacentHTML("afterbegin", html);
                    minPageLoaded = Math.min(minPageLoaded, page);
                }
            }
        } catch (err) {
            console.error("Error loading page", err);
        } finally {
            document.getElementById("loading").classList.add("d-none");
            isLoading = false;
        }
    }

    // Infinite scroll
    let scrollTimeout;
    window.addEventListener("scroll", () => {
        clearTimeout(scrollTimeout);
        scrollTimeout = setTimeout(() => {
            const scrollTop = window.scrollY;
            const windowHeight = window.innerHeight;
            const documentHeight = document.documentElement.scrollHeight;

            if (scrollTop + windowHeight >= documentHeight - preloadOffset) {
                loadPage(maxPageLoaded + 1, "down");
            }

            if (scrollTop <= preloadOffset && minPageLoaded > 1) {
                loadPage(minPageLoaded - 1, "up");
            }
        }, 100);
    });

    // Sorting
    document.querySelectorAll("#repoTable th.sortable").forEach(th => {
        th.addEventListener("click", () => {
            const column = th.dataset.sort;
            if (currentSort.column === column) {
                currentSort.order = currentSort.order === "asc" ? "desc" : "asc";
            } else {
                currentSort.column = column;
                currentSort.order = "asc";
            }

            // Reload from page 1 with new sort
            document.getElementById("repoBody").innerHTML = "";
            minPageLoaded = 1;
            maxPageLoaded = 0;
            loadPage(1, "down");
        });
    });

    // Initial load
    loadPage(1, "down");
})();
