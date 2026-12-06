var lstBodyfocus = [];
var lsttraningtype = [];
var lstdifficalty = [];
var lstEquipment = [];
var MinDuration;
var MaxDuration;
var MinCalorieBurn;
var MaxCalorieBurn;
var CurPage = 1;
let formSearch = document.querySelector("#formSearch");
var SearchTearmValue = document.getElementById("searchTearm");
let lstSort = document.querySelector("#lstSort");
let NoResult = document.querySelector("#NoResult");
let Paging = document.querySelector("#Paging");
let searchTearm = "";
let SortOrder = "";
let Sortby = "";

function ShowAll() {
    lstBodyfocus = [];
    lsttraningtype = [];
    lstdifficalty = [];
    lstEquipment = [];
    MinDuration = null;
    MaxDuration = null;
    MinCalorieBurn = null;
    MaxCalorieBurn = null;
    Sortby = "";
    SortOrder = "";
    searchTearm = "";
    CurPage = 1;
    document.querySelectorAll('input[name="bodyfocus"], input[name="traningtype"], input[name="difficulty"], input[name="equipment"]').forEach((el) => { el.checked = false; });
    ["Minduration", "Maxduration", "MinCalorieBurn", "MaxCalorieBurn"].forEach((id) => {
        const el = document.getElementById(id);
        if (el) el.value = "";
    });
    if (SearchTearmValue) SearchTearmValue.value = "";
    if (lstSort) lstSort.value = "";
    GetAll();
}

function RenderRow(container, { ratePercentage, bodyFocus, burnEstimate, detail, difficulty, duration, equipments, id, image, price, shortDescription, title, traningType, video, isFavorite }) {
    const safeTitle = LiaqatiCatalog.escapeHtml(title);
    const imgSrc = image || "/images/default.png";
    const favBtn = LiaqatiCatalog.renderFavoriteButton(isFavorite, `AddFavoriteExercises('${id}')`);
    const rateHtml = LiaqatiCatalog.renderStars(ratePercentage);

    let row = document.createElement('div');
    row.className = 'col-sm-6 col-lg-3 p-3';
    row.innerHTML = `
        <div class="card ex-card bg-white h-100">
            <div class="position-relative" style="height: 210px; overflow: hidden;">
                <a href="/Exercises/ExercisesDetiles/${id}" class="d-block w-100 h-100">
                    <img src="${imgSrc}" class="w-100 h-100 object-fit-cover" alt="${safeTitle}" />
                </a>
                ${favBtn}
                <div class="ex-play"><i class="bi bi-play-fill"></i></div>
            </div>
            <div class="ex-card-body">
                <span class="ex-duration">${duration || 0} دقيقة / التمرين</span>
                <a href="/Exercises/ExercisesDetiles/${id}" class="text-decoration-none">
                    <h6 class="ex-card-title">${safeTitle}</h6>
                </a>
                <div class="mb-2">${rateHtml}</div>
                <div class="ex-card-footer">
                    <span class="ex-price tnums">${price && price > 0 ? LiaqatiCatalog.formatPrice(price) : "مجاني"}</span>
                    <a href="/Exercises/ExercisesDetiles/${id}" class="ex-cart text-decoration-none">
                        ابدأ الآن
                        <i class="bi bi-arrow-left-short fs-5"></i>
                    </a>
                </div>
            </div>
        </div>`;

    container.appendChild(row);
}

function RenderSkeletonCards(containerId) {
    var container = document.getElementById(containerId);
    if (!container) return;
    for (var i = 0; i < 8; i++) {
        let row = document.createElement('div');
        row.className = 'col-sm-6 placeholder-wave col-lg-3 p-3';
        row.innerHTML = `
            <div class="card ex-card bg-white h-100">
                <div class="position-relative placeholder" style="height: 210px"></div>
                <div class="ex-card-body">
                    <span class="placeholder col-5 rounded-pill mb-2"></span>
                    <h6 class="placeholder col-9 mb-3"></h6>
                    <div class="d-flex justify-content-between mt-auto pt-2">
                        <span class="placeholder col-3"></span>
                        <span class="placeholder col-5 rounded-pill" style="height:34px;"></span>
                    </div>
                </div>
            </div>`;
        container.appendChild(row);
    }
}

async function postData(url = "", data = {}) {
    return await LiaqatiCatalog.fetchJson(url, {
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

if (lstSort) {
    lstSort.addEventListener('change', () => {
        CurPage = 1;
        const parsed = LiaqatiCatalog.parseSortSelection(lstSort.value);
        Sortby = parsed.sortBy;
        SortOrder = parsed.sortOrder;
        GetAll();
    });
}

if (formSearch) {
    formSearch.addEventListener("submit", (e) => {
        e.preventDefault();
        CurPage = 1;
        searchTearm = SearchTearmValue ? SearchTearmValue.value : "";
        GetAll();
    });
}

var bodyfocusCheckboxes = document.getElementsByName("bodyfocus");
bodyfocusCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstBodyfocus = renderList(bodyfocusCheckboxes);
        GetAll();
    });
});

var traningtypeCheckboxes = document.getElementsByName("traningtype");
traningtypeCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lsttraningtype = renderList(traningtypeCheckboxes);
        GetAll();
    });
});

var difficultyCheckboxes = document.getElementsByName("difficulty");
difficultyCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstdifficalty = renderList(difficultyCheckboxes);
        GetAll();
    });
});

var equipmentCheckboxes = document.getElementsByName("equipment");
equipmentCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstEquipment = renderList(equipmentCheckboxes);
        GetAll();
    });
});

function renderList(checkboxesSelector) {
    let checkedList = [];
    for (var checkbox of checkboxesSelector) {
        if (checkbox.checked) checkedList.push(checkbox.value);
    }
    return checkedList;
}

function MinCalorieBurnChange() {
    var x = document.getElementById("MinCalorieBurn");
    MinCalorieBurn = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    GetAll();
}

function MaxCalorieBurnChange() {
    var x = document.getElementById("MaxCalorieBurn");
    MaxCalorieBurn = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    GetAll();
}

function MinDurationChange() {
    var x = document.getElementById("Minduration");
    MinDuration = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    GetAll();
}

function MaxDurationChange() {
    var x = document.getElementById("Maxduration");
    MaxDuration = x && x.value.length > 0 ? x.value : null;
    CurPage = 1;
    GetAll();
}

function GetAll() {
    var rowEl = document.getElementById("rowExercisesIndex");
    if (!rowEl) return;
    rowEl.innerHTML = "";
    if (NoResult) NoResult.innerHTML = "";
    RenderSkeletonCards('rowExercisesIndex');

    var parms = {
        bodyFocus: lstBodyfocus,
        traningType: lsttraningtype,
        difficulty: lstdifficalty,
        equipment: lstEquipment,
        MinDuration: MinDuration,
        MaxDuration: MaxDuration,
        Min: MinCalorieBurn,
        Max: MaxCalorieBurn,
        SortBy: Sortby,
        SortOrder: SortOrder,
        SearchTearm: searchTearm,
        CurPage: CurPage,
        Size: 12
    };

    if (!navigator.onLine) {
        rowEl.innerHTML = "";
        if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
        return;
    }

    postData("/api/ExerciseApi/searchforExercise", parms).then((data) => {
        rowEl.innerHTML = "";
        if (NoResult) NoResult.innerHTML = "";
        if (data && data.listOfData && data.listOfData.length > 0) {
            data.listOfData.forEach(p => RenderRow(rowEl, p));
        } else {
            RenderNoResult();
        }
        if (data) {
            RenderPagination(data);
            RenderCounters(data);
        }
    }).catch((er) => {
        console.error(er);
    });
}

GetAll();

function RenderNoResult() {
    if (NoResult) {
        NoResult.innerHTML = LiaqatiCatalog.renderNoResultCard("ShowAll()");
    }
}

function NextPage(JsonData) {
    if (CurPage < JsonData.totalPages) {
        CurPage++;
        GetAll();
    }
}

function PrevPage() {
    if (CurPage > 1) {
        CurPage--;
        GetAll();
    }
}

function GetPage(index) {
    CurPage = parseInt(index);
    GetAll();
}

function RenderCounters(JsonData) {
    if (!JsonData) return;
    var labels = document.getElementsByTagName('LABEL');
    var BodyFoucs = [];
    var TraningType = [];
    var Equipment = [];
    var Difficulty = [];
    for (var i = 0; i < labels.length; i++) {
        if (labels[i].htmlFor != '') {
            if (labels[i].htmlFor.startsWith('BodyFoucs')) BodyFoucs.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('TraningType')) TraningType.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('Equipment')) Equipment.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('Difficulty')) Difficulty.push(labels[i]);
        }
    }

    LiaqatiCatalog.bindCounters(BodyFoucs, JsonData.bodyfocusCounters);
    LiaqatiCatalog.bindCounters(Equipment, JsonData.equipmentCounters);
    LiaqatiCatalog.bindCounters(TraningType, JsonData.traningTypeCounters);
    LiaqatiCatalog.bindCounters(Difficulty, JsonData.difficultyCounters);
}

async function AddFavoriteExercises(id) {
    var res = await AddFavoritesToExercises(id);
    LiaqatiCatalog.handleFavoriteResult(res, () => GetAll());
}

async function AddFavoritesToExercises(id) {
    return await LiaqatiCatalog.fetchJson(`/api/ExerciseApi/AddFavoritesExercises/${encodeURIComponent(id)}`, {
        method: "GET"
    });
}
