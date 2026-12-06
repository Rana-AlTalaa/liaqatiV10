


async function AddFavoritesToArticles(id) {
    try {
        const response = await fetch(`/api/ArticlesApi/AddFavoritesToArticles/${encodeURIComponent(id)}`, {
            method: "GET",
            credentials: "same-origin"
        });
        if (response.ok) {
            return await response.json();
        }
        console.error("Failed to toggle article favorite:", response.status);
    } catch (err) {
        console.error(err);
    }
    return null;
}

async function AddFavoriteArticles(id, tag) {
    const isAdded = await AddFavoritesToArticles(id);
    if (isAdded === true || isAdded === "true") {
        const target = tag.querySelector(".btn-add-to-favorite") || tag;
        target.innerHTML = `<i class="bi bi-heart-fill fs-5 text-danger" aria-hidden="true"></i>`;
        tag.setAttribute("title", "إزالة من المفضلة");
    } else if (isAdded === false || isAdded === "false") {
        const target = tag.querySelector(".btn-add-to-favorite") || tag;
        target.innerHTML = `<i class="bi bi-heart-fill fs-5 text-secondary" aria-hidden="true"></i>`;
        tag.setAttribute("title", "أضف إلى المفضلة");
    } else {
        if (typeof ShowNotLoginAlert === "function") {
            ShowNotLoginAlert();
        } else {
            window.location = "/Identity/Account/Login";
        }
    }
}