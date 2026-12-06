var lstBodyfocus = [];
var lsttraningtype = [];
var lstdifficalty = [];
var lstEquipment = [];
var lstProgramlength = [];
var MinDuration;
var MaxDuration;
var MindurationValue = document.getElementById("Minduration");
var MaxdurationValue = document.getElementById("Maxduration");
let formSearch = document.querySelector("#formSearch");
let searchTearmInput = document.querySelector("#searchTearm");
let NoResult = document.querySelector("#NoResult");
let ProgramApiResult;
let ProgramContainer = document.querySelector("#ProgramContainer");
let Paging = document.querySelector("#Paging");
let lstSort = document.querySelector("#lstSort");
let CurPage = 1;
let Sortby = "";
let SortOrder = "";
var searchTearm = "";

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
    lstBodyfocus = [];
    lsttraningtype = [];
    lstdifficalty = [];
    lstEquipment = [];
    lstProgramlength = [];
    MinDuration = null;
    MaxDuration = null;
    document.querySelectorAll('input[name="bodyfocus"], input[name="traningtype"], input[name="difficulty"], input[name="equipment"], input[name="programlength"]').forEach((el) => { el.checked = false; });
    if (MindurationValue) MindurationValue.value = "";
    if (MaxdurationValue) MaxdurationValue.value = "";
    if (searchTearmInput) searchTearmInput.value = "";
    if (lstSort) lstSort.value = "";
    getdata(null);
}

async function getdata() {
    RenderSkeletonCards();
    var parms = {
        CurPage: CurPage,
        name: "",
        Specialization: "",
        size: 12,
        bodyFocus: lstBodyfocus,
        traningType: lsttraningtype,
        difficulty: lstdifficalty,
        equipment: lstEquipment,
        MinDuration: MinDuration,
        MaxDuration: MaxDuration,
        SearchTearm: searchTearm,
        length: lstProgramlength,
        SortOrder: SortOrder,
        title: '',
        userId: '',
        sortBy: Sortby
    };

    if (navigator.onLine) {
        ProgramApiResult = await getSportsProgram(parms);
        if (ProgramContainer) ProgramContainer.innerHTML = "";
        if (NoResult) NoResult.innerHTML = "";

        if (ProgramApiResult && ProgramApiResult.listOfData && ProgramApiResult.listOfData.length > 0) {
            ProgramApiResult.listOfData.forEach((p) => RenderCards(p));
        } else {
            RenderNoResult();
        }

        if (ProgramApiResult) {
            RenderPagination(ProgramApiResult);
            RenderCounters(ProgramApiResult);
        }
    } else {
        if (ProgramContainer) ProgramContainer.innerHTML = "";
        if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
    }
}

window.addEventListener('online', () => {
    getAll();
});

function RenderNoResult() {
    if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderNoResultCard("getAll()");
}

window.addEventListener('offline', () => {
    if (ProgramContainer) ProgramContainer.innerHTML = "";
    if (NoResult) NoResult.innerHTML = LiaqatiCatalog.renderOfflineCard();
});

getdata();

function RenderCards(Program) {
    const title = LiaqatiCatalog.escapeHtml(Program.title);
    const categoryName = LiaqatiCatalog.escapeHtml(Program.categoryName || "الأنظمة الرياضية");
    const shortDesc = LiaqatiCatalog.escapeHtml(Program.shortDescription || "برنامج تدريبي متكامل بإشراف مدربي لياقتي");
    const imgSrc = Program.image || "/images/default.png";
    const favBtn = LiaqatiCatalog.renderFavoriteButton(Program.isFavorite, `AddFavoriteProgram('${Program.id}')`);

    const detailsBtn = Program.isPay == 1
        ? `<a href="/SportProgram/ProgramDetails?id=${Program.id}" class="btn bg-white-with-transparent more-details-btn rounded-pill shadow border-0 px-3 py-2 fw-bold">مزيد من التفاصيل</a>`
        : `<a href="/SportProgram/ProgramDetails?id=${Program.id}" class="btn bg-white-with-transparent more-details-btn rounded-pill shadow border-0 px-3 py-2 fw-bold">عرض التفاصيل</a>`;

    const payAction = Program.isPay == 1
        ? `<a href="/SportProgram/ProgramDetails?id=${Program.id}" class="btn-brand btn-brand--sm">متابعة البرنامج</a>`
        : `<button type="button" title="الاشتراك بالبرنامج" onclick="ShowNotPayProgram('${Program.id}', this)" class="btn-brand btn-brand--sm">اشترك الآن</button>`;

    let card = document.createElement("div");
    card.className = "col p-3";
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
                    ${detailsBtn}
                </div>
            </div>

            <div class="card-body d-flex flex-column justify-content-between p-3">
                <div>
                    <h6 class="card-title fw-bold text-dark mb-2">${title}</h6>
                    <div class="d-flex justify-content-between align-items-start gap-2 mb-3">
                        <p class="card-subtitle text-secondary small mb-0">${shortDesc}</p>
                        <span class="fw-bold tnums text-nowrap" style="color: var(--brand-800, #632189); font-size: 1.05rem;">${LiaqatiCatalog.formatPrice(Program.price)}</span>
                    </div>
                </div>

                <div class="d-flex justify-content-between align-items-center pt-2 border-top">
                    <span class="badge-brand">${Program.length || 0} أسبوع</span>
                    ${payAction}
                </div>
            </div>
        </div>`;

    ProgramContainer.appendChild(card);
}

function RenderSkeletonCards() {
    if (!ProgramContainer) return;
    ProgramContainer.innerHTML = "";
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
        ProgramContainer.appendChild(card);
    }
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

var bodyfocusCheckboxes = document.getElementsByName("bodyfocus");
bodyfocusCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstBodyfocus = renderList(bodyfocusCheckboxes);
        getdata(null);
    });
});

var traningtypeCheckboxes = document.getElementsByName("traningtype");
traningtypeCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lsttraningtype = renderList(traningtypeCheckboxes);
        getdata(null);
    });
});

var ProgramLengthCheckboxes = document.getElementsByName("programlength");
ProgramLengthCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstProgramlength = renderList(ProgramLengthCheckboxes);
        getdata(null);
    });
});

var difficultyCheckboxes = document.getElementsByName("difficulty");
difficultyCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstdifficalty = renderList(difficultyCheckboxes);
        getdata(null);
    });
});

var equipmentCheckboxes = document.getElementsByName("equipment");
equipmentCheckboxes.forEach((chBox) => {
    chBox.addEventListener("change", () => {
        CurPage = 1;
        lstEquipment = renderList(equipmentCheckboxes);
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

function MinDurationChange() {
    var x = MindurationValue ? Number(MindurationValue.value) : 0;
    MinDuration = x > 0 ? x : null;
    CurPage = 1;
    getdata(null);
}

function MaxDurationChange() {
    var x = MaxdurationValue ? Number(MaxdurationValue.value) : 0;
    MaxDuration = x > 0 ? x : null;
    CurPage = 1;
    getdata(null);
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
    var BodyFoucs = [];
    var TraningType = [];
    var Equipment = [];
    var Difficulty = [];
    var ProgramLength = [];
    for (var i = 0; i < labels.length; i++) {
        if (labels[i].htmlFor != '') {
            if (labels[i].htmlFor.startsWith('BodyFoucs')) BodyFoucs.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('TraningType')) TraningType.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('Equipment')) Equipment.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('Difficulty')) Difficulty.push(labels[i]);
            else if (labels[i].htmlFor.startsWith('programlength')) ProgramLength.push(labels[i]);
        }
    }

    LiaqatiCatalog.bindCounters(BodyFoucs, JsonData.bodyfocusCounters);
    LiaqatiCatalog.bindCounters(Equipment, JsonData.equipmentCounters);
    LiaqatiCatalog.bindCounters(TraningType, JsonData.traningTypeCounters);
    LiaqatiCatalog.bindCounters(Difficulty, JsonData.difficultyCounters);
    LiaqatiCatalog.bindCounters(ProgramLength, JsonData.programLengthCounters);
}

async function AddFavoriteProgram(id) {
    var res = await AddFavoritesToProgram(id);
    LiaqatiCatalog.handleFavoriteResult(res, () => getdata(null));
}

function ShowNotPayProgram(id) {
    Swal.fire({
        text: "هل تريد الاشتراك في هذا البرنامج الآن؟",
        showCancelButton: true,
        confirmButtonColor: '#8E3AB8',
        cancelButtonColor: '#D64545',
        confirmButtonText: 'نعم، اشترك',
        cancelButtonText: 'إلغاء'
    }).then((result) => {
        if (result.isConfirmed) {
            window.location = `/SportProgram/Index?id=${encodeURIComponent(id)}`;
        }
    });
}
