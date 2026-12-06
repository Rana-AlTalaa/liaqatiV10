async function countExercies(id, week, day) {
    return await LiaqatiCatalog.fetchJson(
        `/api/ProgramExercies/CountExersie?id=${encodeURIComponent(id)}&week=${encodeURIComponent(week)}&day=${encodeURIComponent(day)}`,
        { method: "GET" }
    );
}
