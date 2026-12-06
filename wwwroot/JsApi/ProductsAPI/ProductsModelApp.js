let ProductsApiResult;
let ProductContainer = document.querySelector("#ProductContainer");
let formSearch = document.querySelector("#formSearch");
let searchTearmInput = document.querySelector("#searchTearm");
let NoResult = document.querySelector("#NoResult");
let Paging = document.querySelector("#Paging");
let lstCate = document.querySelector("#lstCate");
let lstSort = document.querySelector("#lstSort");
let countofcart = document.querySelector("#countofcart");

let searchTearm = "";
let selectListCategory = "";
let SortOrder = "";
let Sortby = "";
let CurPage = 1;

async function addprotocart(id, btnEl) {
    if (btnEl) btnEl.classList.add("busy");
    var count = await AddCart(id);
    if (btnEl) btnEl.classList.remove("busy");

    if (count !== null && count !== undefined) {
        if (countofcart) countofcart.innerHTML = count;
        if (btnEl) {
            btnEl.classList.add("added");
            btnEl.innerHTML = '<i class="bi bi-check2 fs-5 m-0"></i>';
            setTimeout(() => {
                btnEl.classList.remove("added");
                btnEl.innerHTML = '<i class="bx bx-cart-add fs-4 m-0"></i>';
            }, 1400);
        }
    }
}

if (lstCate) {
    lstCate.addEventListener('change', () => {
        CurPage = 1;
        selectListCategory = lstCate.value;
        getdata(null);
    });
}

if (lstSort) {
    lstSort.addEventListener('change', () => {
        CurPage = 1;
        const parsed = LiaqatiCatalog.parseSortSelection(lstSort.value);
        Sortby = parsed.sortBy;
        SortOrder = parsed.sortOrder;
        getdata(null);
    });
}

async function getdata(categoryid) {
    RenderSkeletonCards();
    var parms = {
        curPage: CurPage,
        size: 12,
        sortBy: Sortby,
        sortOrder: SortOrder,
        minPrice: null,
        maxPrice: null,
        title: "",
        categoryId: selectListCategory,
        searchTearm: searchTearm
    };

    if (navigator.onLine) {
        ProductsApiResult = await getProducts(parms);
        if (ProductContainer) ProductContainer.innerHTML = "";
        if (NoResult) NoResult.innerHTML = "";

        if (ProductsApiResult && ProductsApiResult.listOfData && ProductsApiResult.listOfData.length > 0) {
            ProductsApiResult.listOfData.forEach((p) => RenderCards(p));
        } else {
            RenderNoResult();
        }
        if (ProductsApiResult) RenderPagination(ProductsApiResult);
    } else {
        if (ProductContainer) ProductContainer.innerHTML = "";
        if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
    }
}

getdata(null);

function getAll() {
    CurPage = 1;
    searchTearm = "";
    selectListCategory = "";
    Sortby = "";
    SortOrder = "";
    if (searchTearmInput) searchTearmInput.value = "";
    if (lstCate) lstCate.value = "";
    if (lstSort) lstSort.value = "";
    getdata(null);
}

window.addEventListener('online', () => {
    getAll();
});

window.addEventListener('offline', () => {
    if (ProductContainer) ProductContainer.innerHTML = "";
    if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
});

if (formSearch) {
    formSearch.addEventListener("submit", (e) => {
        e.preventDefault();
        CurPage = 1;
        searchTearm = searchTearmInput ? searchTearmInput.value : "";
        getdata(null);
    });
}

function RenderCards(Product) {
    const title = LiaqatiCatalog.escapeHtml(Product.title);
    const categoryName = LiaqatiCatalog.escapeHtml(Product.categoryName || "منتجات لياقتي");
    const imgs = Array.isArray(Product.images) ? Product.images : [];
    const favBtn = LiaqatiCatalog.renderFavoriteButton(Product.isFavorite, `AddFavorite('${Product.id}')`);

    let imageHtml = "";
    if (imgs.length > 1) {
        imageHtml = `
            <div class="position-relative box-img w-100">
                <a href="/Products/ProductDetails/${Product.id}" class="d-block w-100 h-100">
                    <img src="${imgs[1]}" class="position-absolute object-fit-cover w-100 h-100 start-0 top-0" alt="${title}">
                    <img src="${imgs[0]}" class="position-absolute object-fit-cover w-100 h-100 start-0 top-0" alt="${title}">
                </a>
                ${favBtn}
            </div>`;
    } else {
        const imgSrc = imgs.length === 1 ? imgs[0] : "/images/default.png";
        imageHtml = `
            <div class="position-relative box-img1 w-100">
                <a href="/Products/ProductDetails/${Product.id}" class="d-block w-100 h-100">
                    <img src="${imgSrc}" class="position-absolute object-fit-cover w-100 h-100 start-0 top-0" alt="${title}">
                </a>
                ${favBtn}
            </div>`;
    }

    const rateHtml = LiaqatiCatalog.renderStars(Product.percentageRate);

    let card = document.createElement("div");
    card.className = "col p-2 p-xl-3";
    card.innerHTML = `
        <div class="card h-100 overflow-hidden product-card bg-white p-0">
            ${imageHtml}
            <div class="card-body d-flex flex-column justify-content-between p-3">
                <div>
                    <div class="d-flex justify-content-between align-items-center mb-2 gap-2">
                        <span class="badge-brand">${categoryName}</span>
                        ${rateHtml}
                    </div>
                    <a href="/Products/ProductDetails/${Product.id}" class="text-decoration-none">
                        <h6 class="fw-bold mb-2 text-dark">${title}</h6>
                    </a>
                </div>
                <div class="d-flex justify-content-between align-items-center pt-2 border-top">
                    <h5 class="fw-bold m-0 tnums" style="color: var(--brand-800, #632189);">${LiaqatiCatalog.formatPrice(Product.price)}</h5>
                    <button type="button" title="إضافة إلى السلة" aria-label="إضافة إلى السلة"
                            onclick="addprotocart('${Product.id}', this)"
                            class="btn add-to-bag-btn d-flex justify-content-center align-items-center">
                        <i class="bx bx-cart-add fs-4 m-0"></i>
                    </button>
                </div>
            </div>
        </div>`;

    ProductContainer.appendChild(card);
}

function RenderNoResult() {
    if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderNoResultCard("getAll()");
}

function RenderSkeletonCards() {
    if (!ProductContainer) return;
    ProductContainer.innerHTML = "";
    for (var i = 0; i < 9; i++) {
        let card = document.createElement("div");
        card.className = "col placeholder-wave p-2 p-xl-3";
        card.innerHTML = `
            <div class="card placeholder-wave h-100 shadow-sm overflow-hidden boradius border p-0">
                <div class="position-relative box-img w-100 placeholder"></div>
                <div class="card-body p-3">
                    <div class="d-flex justify-content-between mb-2">
                        <span class="placeholder col-4 rounded-pill"></span>
                        <span class="placeholder col-4"></span>
                    </div>
                    <p class="placeholder w-75 mb-3"></p>
                    <div class="d-flex justify-content-between align-items-center">
                        <span class="placeholder col-4"></span>
                        <span class="placeholder rounded-circle" style="width:44px;height:44px;"></span>
                    </div>
                </div>
            </div>`;
        ProductContainer.appendChild(card);
    }
}

function NextPage(JsonData) {
    if (CurPage < JsonData.totalPages) {
        CurPage++;
        getdata(null);
    }
}

function PrevPage() {
    if (CurPage > 1) {
        CurPage--;
        getdata(null);
    }
}

function GetPage(index) {
    CurPage = parseInt(index);
    getdata(null);
}

async function AddFavorite(id) {
    var res = await AddFavoritesToProduct(id);
    LiaqatiCatalog.handleFavoriteResult(res, () => getdata(null));
}
