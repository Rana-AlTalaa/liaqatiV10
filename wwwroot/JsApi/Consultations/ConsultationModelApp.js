let ConsultationApiResult;
let ConsultationContainer = document.querySelector("#ConsultationsContainer");
let Paging = document.querySelector("#Paging");
let CurPage = 1;

function getConsultationFilters() {
    const searchEl = document.querySelector("#searchTearm, input[name='SearchTearm']");
    const sortEl = document.getElementById("lstSort");
    const typeEl = document.getElementById("lstType");
    return {
        CurPage: CurPage,
        size: 6,
        SearchTearm: searchEl ? searchEl.value.trim() : "",
        SortBy: sortEl ? sortEl.value : "",
        CategoryId: typeEl && typeEl.value ? typeEl.value : null
    };
}

function hydrateFiltersFromUrl() {
    const params = new URLSearchParams(window.location.search);
    const searchEl = document.querySelector("#searchTearm, input[name='SearchTearm']");
    const sortEl = document.getElementById("lstSort");
    const typeEl = document.getElementById("lstType");
    if (searchEl && params.has("SearchTearm")) searchEl.value = params.get("SearchTearm") || "";
    if (sortEl && params.has("SortBy")) sortEl.value = params.get("SortBy") || "";
    if (typeEl && params.has("CategoryId")) typeEl.value = params.get("CategoryId") || "";
}

function resetConsultations() {
    const searchEl = document.querySelector("#searchTearm, input[name='SearchTearm']");
    const sortEl = document.getElementById("lstSort");
    const typeEl = document.getElementById("lstType");
    if (searchEl) searchEl.value = "";
    if (sortEl) sortEl.value = "";
    if (typeEl) typeEl.value = "";
    CurPage = 1;
    getdata(null);
}

async function getdata(categoryid) {
    if (!ConsultationContainer) return;
    RenderSkeletonCards();

    const parms = getConsultationFilters();
    if (categoryid) {
        parms.CategoryId = categoryid;
    }

    ConsultationApiResult = await getConsultations(parms);
    ConsultationContainer.innerHTML = "";

    if (!ConsultationApiResult || !Array.isArray(ConsultationApiResult.listOfData)) {
        ConsultationContainer.innerHTML = LiaqatiCatalog.renderOfflineCard();
        if (Paging) Paging.innerHTML = "";
        return;
    }

    if (ConsultationApiResult.listOfData.length === 0) {
        ConsultationContainer.innerHTML = LiaqatiCatalog.renderNoResultCard("resetConsultations()");
    } else {
        ConsultationApiResult.listOfData.forEach((p) => RenderCards(p));
    }

    if (typeof RenderPagination === "function") {
        RenderPagination(ConsultationApiResult);
    }
}

document.addEventListener("DOMContentLoaded", function () {
    hydrateFiltersFromUrl();

    const formSearch = document.getElementById("formSearch");
    if (formSearch) {
        formSearch.addEventListener("submit", function (e) {
            e.preventDefault();
            CurPage = 1;
            getdata(null);
        });
    }

    const sortEl = document.getElementById("lstSort");
    if (sortEl) {
        sortEl.addEventListener("change", function () {
            CurPage = 1;
            getdata(null);
        });
    }

    const typeEl = document.getElementById("lstType");
    if (typeEl) {
        typeEl.addEventListener("change", function () {
            CurPage = 1;
            getdata(null);
        });
    }

    getdata(null);
});

function RenderCards(Consultation) {
    const esc = LiaqatiCatalog.escapeHtml;
    const uname = esc([Consultation.user?.fname, Consultation.user?.lname].filter(Boolean).join(" ") || "مستخدم");
    const ageText = Consultation.user?.dateOfBirth
        ? Math.max(1, new Date().getFullYear() - new Date(Consultation.user.dateOfBirth).getFullYear())
        : "—";
    const categoryName = esc(Consultation.category?.name || "استشارة عامة");
    const title = esc(Consultation.title || "");
    const dateText = esc(formarDate(Consultation.createdDate));
    const detailsUrl = `/Consultations/Replyconsultation/${encodeURIComponent(Consultation.id || "")}`;

    const card = document.createElement("div");
    card.className = "col p-2";
    card.innerHTML = `
        <div class="card border-0 shadow-sm rounded-4">
            <div class="card-body p-3 p-md-4">
                <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-2">
                    <div class="d-flex flex-wrap gap-3 text-muted small">
                        <span><i class="bi bi-person me-1"></i>${uname}</span>
                        <span><i class="bi bi-hourglass-split me-1"></i>العمر: ${esc(ageText)}</span>
                        <span><i class="bi bi-calendar3 me-1"></i>${dateText}</span>
                    </div>
                    <span class="badge-brand">${categoryName}</span>
                </div>
                <h5 class="card-title fw-bold text-dark mb-3">
                    <a href="${detailsUrl}" class="text-decoration-none text-dark">${title}</a>
                </h5>
                <hr class="my-2 opacity-25" />
                <div class="d-flex justify-content-between align-items-center mt-2">
                    <span class="text-muted small"><i class="bi bi-eye me-1"></i>${Number(Consultation.viewsNumber || 0)} مشاهدة</span>
                    <a href="${detailsUrl}" class="btn-brand btn-sm fw-bold rounded-3 px-3 py-2 text-decoration-none">
                        <i class="bi bi-chat-dots me-1"></i>عرض الإجابة والدردشة
                    </a>
                </div>
            </div>
        </div>`;

    ConsultationContainer.appendChild(card);
}

function RenderSkeletonCards() {
    ConsultationContainer.innerHTML = "";
    for (let i = 0; i < 4; i++) {
        const card = document.createElement("div");
        card.className = "col placeholder-wave p-2";
        card.innerHTML = `
            <div class="card border-0 shadow-sm rounded-4">
                <div class="card-body p-4">
                    <div class="d-flex justify-content-between mb-3">
                        <span class="placeholder col-4 rounded"></span>
                        <span class="placeholder col-2 rounded-pill"></span>
                    </div>
                    <h5 class="placeholder col-8 rounded mb-3"></h5>
                    <hr class="opacity-25" />
                    <div class="d-flex justify-content-between align-items-center">
                        <span class="placeholder col-3 rounded"></span>
                        <span class="btn btn-brand disabled placeholder col-3 rounded-3"></span>
                    </div>
                </div>
            </div>`;
        ConsultationContainer.appendChild(card);
    }
}

function NextPage(JsonData) {
    if (JsonData && CurPage < JsonData.totalPages) {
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
    CurPage = parseInt(index, 10) || 1;
    getdata(null);
}

function formarDate(dat) {
    if (!dat) return "";
    const date = new Date(dat);
    if (isNaN(date.getTime())) return "";
    const months = ["يناير", "فبراير", "مارس", "إبريل", "مايو", "يونيو",
        "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر"];
    return `${months[date.getMonth()]} ${date.getFullYear()}`;
}

