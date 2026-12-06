async function getProducts(data = {}) {
    return await LiaqatiCatalog.fetchJson('/api/ProductApi/SearchForProduct', {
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

async function AddFavoritesToProduct(id) {
    return await LiaqatiCatalog.fetchJson(`/api/FavoritesApi/AddFavorites/${encodeURIComponent(id)}`, {
        method: "GET"
    });
}

async function AddCart(id) {
    try {
        var response = await fetch(`/api/CartApi/AddToCart/${encodeURIComponent(id)}`, {
            method: "GET",
            credentials: "same-origin"
        });
        if (response.status === 401) {
            var returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
            window.location.href = "/Identity/Account/Login?ReturnUrl=" + returnUrl;
            return null;
        }
        if (response.ok) {
            return await response.json();
        }
        console.error("AddToCart failed:", response.status);
    } catch (err) {
        console.error("Network error:", err);
    }
    return null;
}

async function CountCart() {
    return await LiaqatiCatalog.fetchJson('/api/CartApi/CountCart', {
        method: "GET"
    });
}

async function CountFunCart() {
    var countEl = document.getElementById('countofcart');
    if (!countEl) return;
    var count = await CountCart();
    if (count !== null && count !== undefined) {
        countEl.innerHTML = count;
    }
}
