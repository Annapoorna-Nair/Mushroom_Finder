(function () {
    "use strict";

    const page = document.querySelector(".forum-page");
    if (!page) {
        return;
    }

    const categoryButtons = Array.from(page.querySelectorAll(".forum-categories [data-category]"));
    const resetButton = page.querySelector(".forum-reset-category");
    const posts = Array.from(page.querySelectorAll("[data-post-category]"));
    const postList = page.querySelector(".forum-post-list");
    const status = page.querySelector("#forum-result-status");
    const fullFeedEmpty = page.querySelector('[data-empty-state="full-feed"]');
    const categoryEmpty = page.querySelector('[data-empty-state="category"]');
    const emptyCategoryMessage = page.querySelector("[data-empty-category-message]");
    const displayLabels = {
        "All posts": "All Posts",
        "ID Request": "Help Me Identify",
        "Just Sharing": "Share a Discovery",
        "My posts": "My Posts"
    };

    function getCategoryDisplayLabel(category) {
        return displayLabels[category] || category;
    }

    function isPostVisibleForCategory(post, category) {
        if (category === "All posts") {
            return true;
        }

        if (category === "My posts") {
            return post.dataset.postOwned === "true";
        }

        return post.dataset.postCategory === category;
    }

    function applyFilter(category) {
        let visibleCount = 0;

        posts.forEach(function (post) {
            const isVisible = isPostVisibleForCategory(post, category);
            post.hidden = !isVisible;
            if (isVisible) {
                visibleCount += 1;
            }
        });

        categoryButtons.forEach(function (button) {
            const selected = button.dataset.category === category;
            button.setAttribute("aria-pressed", selected ? "true" : "false");
            button.classList.toggle("forum-category-selected", selected);
        });

        const feedIsEmpty = posts.length === 0;
        postList.hidden = feedIsEmpty || visibleCount === 0;
        if (fullFeedEmpty) {
            fullFeedEmpty.hidden = !feedIsEmpty;
        }

        const categoryIsEmpty = !feedIsEmpty && visibleCount === 0;
        categoryEmpty.hidden = !categoryIsEmpty;
        if (categoryIsEmpty) {
            const emptyMessage = category === "My posts"
                ? "You haven't created any posts yet."
                : "No posts in this category yet.";
            emptyCategoryMessage.textContent = emptyMessage;
            status.textContent = emptyMessage;
        } else if (feedIsEmpty) {
            status.textContent = "Be the first to share a mushroom discovery!";
        } else if (category === "All posts") {
            status.textContent = "Showing " + visibleCount + " post" + (visibleCount === 1 ? "." : "s.");
        } else {
            status.textContent = "Showing " + visibleCount + " " + getCategoryDisplayLabel(category) + " post" + (visibleCount === 1 ? "." : "s.");
        }
    }

    categoryButtons.forEach(function (button) {
        button.addEventListener("click", function () {
            applyFilter(button.dataset.category);
        });
    });

    if (resetButton) {
        resetButton.addEventListener("click", function () {
            applyFilter("All posts");
            const allPostsButton = categoryButtons.find(function (button) {
                return button.dataset.category === "All posts";
            });
            if (allPostsButton) {
                allPostsButton.focus();
            }
        });
    }

    applyFilter("All posts");
})();
