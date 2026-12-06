async function getHealthyRecipes(data = {}) {
    return await LiaqatiCatalog.fetchJson('/api/HealthyApi/searchforHealty', {
        method: "POST",
        mode: "cors",
        cache: "no-cache",
        credentials: "same-origin",
        headers: { "Content-Type": "application/json" },
        redirect: "follow",
        referrerPolicy: "no-referrer",
        body: JSON.stringify(data)
    });
}

async function AddFavoritesToHealthyRecipe(id) {
    return await LiaqatiCatalog.fetchJson(`/api/HealthyApi/AddFavoritesToHealthy/${encodeURIComponent(id)}`, {
        method: "GET"
    });
}
