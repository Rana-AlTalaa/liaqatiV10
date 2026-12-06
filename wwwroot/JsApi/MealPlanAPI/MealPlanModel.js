async function getMealPlans(data = {}) {
    return await LiaqatiCatalog.fetchJson('/api/MealPlanApi/search', {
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

async function AddFavoritesToMealPlan(id) {
    return await LiaqatiCatalog.fetchJson(`/api/MealPlanApi/AddFavoritesMealPlan/${encodeURIComponent(id)}`, {
        method: "GET"
    });
}
