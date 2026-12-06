async function countHealthyMeal(id, week, day) {
    return await LiaqatiCatalog.fetchJson(
        `/api/MealPlanApi/CountExersie?id=${encodeURIComponent(id)}&week=${encodeURIComponent(week)}&day=${encodeURIComponent(day)}`,
        { method: "GET" }
    );
}
