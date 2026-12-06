async function getSportsProgram(data = {}) {
    return await LiaqatiCatalog.fetchJson('/api/SportsProgramApi/SearchForSportsProgram', {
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

async function AddFavoritesToProgram(id) {
    return await LiaqatiCatalog.fetchJson(`/api/SportsProgramApi/AddFavoritesSportsProgram/${encodeURIComponent(id)}`, {
        method: "GET"
    });
}

async function UpdateTrakingToProgram(id) {
    return await LiaqatiCatalog.fetchJson(`/api/SportsProgramApi/UpdateTraking/${encodeURIComponent(id)}`, {
        method: "GET"
    });
}
