var lstMealType = [];
var lstDietaryType = [];
var MinDuration;
var MaxDuration;
var MinCalorieBurn;
var MaxCalorieBurn;
let Paging = document.querySelector("#Paging");
let lstSort = document.querySelector("#lstSort");
let formSearch = document.querySelector("#formSearch");
let searchTearmInput = document.querySelector("#searchTearm");
let NoResult = document.querySelector("#NoResult");
var searchTearm = "";
let SortOrder = "";
let Sortby = "";
let HealthyRecipesApiResult;
let HealthyRecipeContainer = document.querySelector("#HealthyRecipeContainer");
let CurPage = 1;

async function getdata(categoryid) {
    RenderSkeletonCards();
    var parms = {
        CurPage: CurPage,
        size: 12,
        dietaryType: lstDietaryType,
        mealType: lstMealType,
        SearchTearm: searchTearm,
        MinPrepTime: MinDuration,
        MaxPrepTime: MaxDuration,
        MinCalories: MinCalorieBurn,
        MaxCalories: MaxCalorieBurn,
        userId: '',
        title: '',
        sortBy: Sortby,
        sortOrder: SortOrder
    };

    if (navigator.onLine) {
        HealthyRecipesApiResult = await getHealthyRecipes(parms);
        if (HealthyRecipeContainer) HealthyRecipeContainer.innerHTML = "";
        if (NoResult) NoResult.innerHTML = "";
        if (HealthyRecipesApiResult && HealthyRecipesApiResult.listOfData && HealthyRecipesApiResult.listOfData.length > 0) {
            HealthyRecipesApiResult.listOfData.forEach((p) => RenderCards(p));
        } else {
            RenderNoResult();
        }
        if (HealthyRecipesApiResult) {
            RenderPagination(HealthyRecipesApiResult);
            RenderCounters(HealthyRecipesApiResult);
        }
    } else {
        if (HealthyRecipeContainer) HealthyRecipeContainer.innerHTML = "";
        if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
    }
}

getdata(null);

if (lstSort) {
    lstSort.addEventListener('change', () => {
        CurPage = 1;
        const parsed = LiaqatiCatalog.parseSortSelection(lstSort.value);
        Sortby = parsed.sortBy;
        SortOrder = parsed.sortOrder;
        getdata(null);
    });
}

if (formSearch) {
    formSearch.addEventListener("submit", (e) => {
        e.preventDefault();
        CurPage = 1;
        searchTearm = searchTearmInput ? searchTearmInput.value : "";
        getdata(null);
    });
}

function getAll() {
    CurPage = 1;
    searchTearm = "";
    Sortby = "";
    SortOrder = "";
    lstMealType = [];
    lstDietaryType = [];
    MinDuration = null;
    MaxDuration = null;
    MinCalorieBurn = null;
    MaxCalorieBurn = null;
    document.querySelectorAll('input[name="MealType"], input[name="DietaryType"]').forEach((el) => { el.checked = false; });
    ["Minduration", "Maxduration", "MinCalorieBurn", "MaxCalorieBurn"].forEach((id) => {
        const el = document.getElementById(id);
        if (el) el.value = "";
    });
    if (searchTearmInput) searchTearmInput.value = "";
    if (lstSort) lstSort.value = "";
    getdata(null);
}

window.addEventListener('online', () => {
    getAll();
});

function RenderNoResult() {
    if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderNoResultCard("getAll()");
}

window.addEventListener('offline', () => {
    if (HealthyRecipeContainer) HealthyRecipeContainer.innerHTML = "";
    if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
});

function MinCalorieBurnChange() {
    var x = document.getElementById("MinCalorieBurn");
    MinCalorieBurn = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    getdata(null);
}

function MaxCalorieBurnChange() {
    var x = document.getElementById("MaxCalorieBurn");
    MaxCalorieBurn = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    getdata(null);
}

function MinDurationChange() {
    var x = document.getElementById("Minduration");
    MinDuration = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    getdata(null);
}

function MaxDurationChange() {
    var x = document.getElementById("Maxduration");
    MaxDuration = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    getdata(null);
}

var MealTypeCheckboxes = document.getElementsByName("MealType");
MealTypeCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstMealType = renderList(MealTypeCheckboxes);
        getdata(null);
    });
});

var DietaryTypeCheckboxes = document.getElementsByName("DietaryType");
DietaryTypeCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstDietaryType = renderList(DietaryTypeCheckboxes);
        getdata(null);
    });
});

function renderList(checkboxesSelector) {
    let checkedList = [];
    for (var checkbox of checkboxesSelector) {
        if (checkbox.checked) checkedList.push(checkbox.value);
    }
    return checkedList;
}

function RenderCards(HealthyRecipe) {
    const title = LiaqatiCatalog.escapeHtml(HealthyRecipe.title);
    const mealType = LiaqatiCatalog.escapeHtml(HealthyRecipe.mealType || "وصفة صحية");
    const imgSrc = HealthyRecipe.image || "/images/default.png";
    const favBtn = LiaqatiCatalog.renderFavoriteButton(HealthyRecipe.isFavorite, `AddFavoriteHealthyRecipe('${HealthyRecipe.id}')`);
    const ratePct = Math.round(Number(HealthyRecipe.ratePercentage || 0));

    let card = document.createElement("div");
    card.className = "col p-2 p-xl-3";
    card.innerHTML = `
        <div class="card h-100 product-card overflow-hidden bg-white">
            <div class="position-relative overflow-hidden image-box" style="height: 220px;">
                <a href="/HealthyRecipes/HealthyRecipesDetiles/${HealthyRecipe.id}" class="d-block w-100 h-100">
                    <img src="${imgSrc}" class="card-img-top object-fit-cover w-100 h-100" alt="${title}">
                </a>
                ${favBtn}
            </div>
            <div class="card-body d-flex flex-column justify-content-between p-3">
                <div>
                    <div class="d-flex justify-content-between align-items-center mb-2 gap-2">
                        <span class="badge-brand">${mealType}</span>
                        <div class="d-flex align-items-center gap-1">
                            ${LiaqatiCatalog.renderStars(ratePct)}
                            <small class="text-secondary tnums">(${ratePct}%)</small>
                        </div>
                    </div>
                    <a href="/HealthyRecipes/HealthyRecipesDetiles/${HealthyRecipe.id}" class="text-decoration-none">
                        <h6 class="card-title text-dark fw-bold mb-2">${title}</h6>
                    </a>
                </div>
                <div class="d-flex justify-content-between align-items-center pt-2 border-top text-secondary small">
                    <span class="d-inline-flex align-items-center gap-1">
                        <i class="bi bi-alarm" style="color: var(--brand-600, #8E3AB8);"></i>
                        ${HealthyRecipe.prepTime || 0} دقيقة
                    </span>
                    <span class="d-inline-flex align-items-center gap-1 tnums">
                        <i class="bi bi-fire" style="color: var(--accent-500, #FF725E);"></i>
                        ${HealthyRecipe.calories || 0} سعرة
                    </span>
                </div>
            </div>
        </div>`;

    HealthyRecipeContainer.appendChild(card);
}

function RenderSkeletonCards() {
    if (!HealthyRecipeContainer) return;
    HealthyRecipeContainer.innerHTML = "";
    for (var i = 0; i < 9; i++) {
        let card = document.createElement("div");
        card.className = "col placeholder-wave p-2 p-xl-3";
        card.innerHTML = `
            <div class="card product-card overflow-hidden">
                <div class="position-relative placeholder" style="height: 220px"></div>
                <div class="card-body p-3">
                    <div class="d-flex justify-content-between mb-2">
                        <span class="placeholder col-4 rounded-pill"></span>
                        <span class="placeholder col-4"></span>
                    </div>
                    <h6 class="card-title placeholder col-8 mb-3"></h6>
                    <div class="d-flex justify-content-between pt-2">
                        <span class="placeholder col-4"></span>
                        <span class="placeholder col-4"></span>
                    </div>
                </div>
            </div>`;
        HealthyRecipeContainer.appendChild(card);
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

function RenderCounters(JsonData) {
    if (!JsonData) return;
    var labels = document.getElementsByTagName('LABEL');
    var mealtype = [];
    var dietarytype = [];
    for (var i = 0; i < labels.length; i++) {
        if (labels[i].htmlFor != '') {
            if (labels[i].htmlFor.startsWith('MealType')) mealtype.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('DietaryType')) dietarytype.push(labels[i]);
        }
    }

    LiaqatiCatalog.bindCounters(mealtype, JsonData.mealTypeCounters);
    LiaqatiCatalog.bindCounters(dietarytype, JsonData.dietaryTypeCounters);
}

async function AddFavoriteHealthyRecipe(id) {
    var res = await AddFavoritesToHealthyRecipe(id);
    LiaqatiCatalog.handleFavoriteResult(res, () => getdata(null));
}
