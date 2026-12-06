var lstMealType = [];
var lstDietaryType = [];
var lstProgramlength = [];
let lstMealPlans = [];
let MealPlansContainer = document.querySelector("#mealPlan");
let Paging = document.querySelector("#Paging");
let lstSort = document.querySelector("#lstSort");
let formSearch = document.querySelector("#formSearch");
let searchTearmInput = document.querySelector("#searchTearm");
let NoResult = document.querySelector("#NoResult");
var searchTearm = "";
let SortOrder = "";
let Sortby = "";
let CurPage = 1;

async function getdata(categoryid) {
    RenderSkeletonCards();
    var parms = {
        curPage: CurPage,
        size: 12,
        sortBy: Sortby,
        sortOrder: SortOrder,
        Length: lstProgramlength,
        MealType: lstMealType,
        DietaryType: lstDietaryType,
        SearchTearm: searchTearm,
        title: '',
        userId: '',
        categoryid: '',
        maxPrice: null,
        minprice: null
    };

    if (navigator.onLine) {
        lstMealPlans = await getMealPlans(parms);
        if (MealPlansContainer) MealPlansContainer.innerHTML = "";
        if (NoResult) NoResult.innerHTML = "";
        if (lstMealPlans && lstMealPlans.listOfData && lstMealPlans.listOfData.length > 0) {
            lstMealPlans.listOfData.forEach((p) => RenderCards(p));
        } else {
            RenderNoResult();
        }
        if (lstMealPlans) {
            RenderPagination(lstMealPlans);
            RenderCounters(lstMealPlans);
        }
    } else {
        if (MealPlansContainer) MealPlansContainer.innerHTML = "";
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
    lstProgramlength = [];
    document.querySelectorAll('input[name="MealType"], input[name="DietaryType"], input[name="programlength"]').forEach((el) => { el.checked = false; });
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
    if (MealPlansContainer) MealPlansContainer.innerHTML = "";
    if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
});

function RenderCards(MealPlan) {
    const title = LiaqatiCatalog.escapeHtml(MealPlan.title);
    const categoryName = LiaqatiCatalog.escapeHtml(MealPlan.categoryName || "الأنظمة الغذائية");
    const shortDesc = LiaqatiCatalog.escapeHtml(MealPlan.shortDescription || "");
    const imgSrc = MealPlan.image || "/images/default.png";
    const favBtn = LiaqatiCatalog.renderFavoriteButton(MealPlan.isFavorite, `AddFavoriteMealPlan('${MealPlan.id}')`);

    let card = document.createElement("div");
    card.className = "col-12 col-md-6 col-lg-4 p-3";
    card.innerHTML = `
        <div class="card h-100 shadow-sm meal-plan overflow-hidden bg-white">
            <div class="card-header bg-transparent border-bottom py-2">
                <p class="text-center fw-bold m-0" style="color: var(--brand-700, #7E2FA5); font-size: 0.88rem;"># ${categoryName}</p>
            </div>
            <div class="position-relative hoverable-image" style="height: 210px;">
                <img src="${imgSrc}" class="w-100 position-absolute h-100 top-0 start-0 object-fit-cover" alt="${title}">
                <div class="overlay w-100 position-absolute h-100 top-0 start-0"></div>
                ${favBtn}
                <div class="position-absolute d-flex justify-content-center align-items-center w-100 h-100 p-3 top-0 start-0">
                    <a href="/MealPlan/MealPlanDetails?id=${MealPlan.id}" class="btn bg-white-with-transparent more-details-btn rounded-pill shadow border-0 px-3 py-2 fw-bold">
                        مزيد من التفاصيل
                    </a>
                </div>
            </div>
            <div class="card-body d-flex flex-column justify-content-between p-3">
                <div>
                    <h6 class="card-title fw-bold text-dark mb-2">${title}</h6>
                    <div class="d-flex justify-content-between align-items-start gap-2 mb-3">
                        <p class="card-subtitle text-secondary small mb-0">${shortDesc}</p>
                        <span class="fw-bold tnums text-nowrap" style="color: var(--brand-800, #632189); font-size: 1.05rem;">${LiaqatiCatalog.formatPrice(MealPlan.price)}</span>
                    </div>
                </div>
                <div class="d-flex justify-content-between align-items-center pt-2 border-top">
                    <span class="badge-brand">${MealPlan.length || 0} أسبوع</span>
                    <a href="/MealPlan/MealPlanDetails?id=${MealPlan.id}" class="btn-brand btn-brand--sm">اشترك الآن</a>
                </div>
            </div>
        </div>`;
    MealPlansContainer.appendChild(card);
}

function RenderSkeletonCards() {
    if (!MealPlansContainer) return;
    MealPlansContainer.innerHTML = "";
    for (var i = 0; i < 9; i++) {
        let card = document.createElement("div");
        card.className = "col-12 placeholder-wave col-md-6 col-lg-4 p-3";
        card.innerHTML = `
            <div class="card shadow-sm meal-plan overflow-hidden">
                <div class="card-header justify-content-center d-flex bg-transparent">
                    <p class="text-center placeholder col-6 p-0 m-0"></p>
                </div>
                <div class="position-relative placeholder" style="height: 210px"></div>
                <div class="card-body">
                    <h5 class="card-title placeholder col-8 mb-3"></h5>
                    <p class="card-subtitle placeholder col-10 mb-3"></p>
                    <div class="d-flex justify-content-between align-items-center mt-2">
                        <span class="placeholder col-3 rounded-pill"></span>
                        <span class="placeholder col-4 rounded-pill" style="height:36px;"></span>
                    </div>
                </div>
            </div>`;
        MealPlansContainer.appendChild(card);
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

var MealTypeCheckboxes = document.getElementsByName("MealType");
MealTypeCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstMealType = renderList(MealTypeCheckboxes);
        getdata(null);
    });
});

var ProgramlengthCheckboxes = document.getElementsByName("programlength");
ProgramlengthCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstProgramlength = renderList(ProgramlengthCheckboxes);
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

function RenderCounters(JsonData) {
    if (!JsonData) return;
    var labels = document.getElementsByTagName('LABEL');
    var mealtype = [];
    var dietarytype = [];
    var ProgramLength = [];
    for (var i = 0; i < labels.length; i++) {
        if (labels[i].htmlFor != '') {
            if (labels[i].htmlFor.startsWith('MealType')) mealtype.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('DietaryType')) dietarytype.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('programlength')) ProgramLength.push(labels[i]);
        }
    }

    LiaqatiCatalog.bindCounters(mealtype, JsonData.mealTypeCounters);
    LiaqatiCatalog.bindCounters(dietarytype, JsonData.dietaryTypeCounters);
    LiaqatiCatalog.bindCounters(ProgramLength, JsonData.programLengthCounters);
}

async function AddFavoriteMealPlan(id) {
    var res = await AddFavoritesToMealPlan(id);
    LiaqatiCatalog.handleFavoriteResult(res, () => getdata(null));
}
