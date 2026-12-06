let ExpertsApiResult;
let ExpertsContainer = document.querySelector("#ExpertsContainer");
let Paging = document.querySelector("#Paging");
let CurPage = 1;

var Name = "";
var Spec = "";

function sanitizeSocialUrl(raw) {
    if (!raw || typeof raw !== "string") return null;
    const trimmed = raw.trim();
    return /^https?:\/\//i.test(trimmed) ? trimmed : null;
}

function SearchExpertFun() {
    const nameInput = document.getElementById("name");
    const specSelect = document.getElementById("selectSpecExpert");
    Name = nameInput ? nameInput.value.trim() : "";
    Spec = specSelect && specSelect.selectedIndex >= 0
        ? specSelect.options[specSelect.selectedIndex].value
        : "";
    CurPage = 1;
    getdata();
}

function resetExpertsSearch() {
    const nameInput = document.getElementById("name");
    const specSelect = document.getElementById("selectSpecExpert");
    if (nameInput) nameInput.value = "";
    if (specSelect) specSelect.selectedIndex = 0;
    Name = "";
    Spec = "";
    CurPage = 1;
    getdata();
}

async function getdata() {
    if (!ExpertsContainer) return;
    RenderSkeletonCards();
    const parms = {
        CurPage: CurPage,
        size: 12,
        name: Name,
        Specialization: Spec
    };

    ExpertsApiResult = await getUsers(parms);
    ExpertsContainer.innerHTML = "";

    if (!ExpertsApiResult || !Array.isArray(ExpertsApiResult.listOfData)) {
        ExpertsContainer.innerHTML = `<div class="col-12">${LiaqatiCatalog.renderOfflineCard()}</div>`;
        if (Paging) Paging.innerHTML = "";
        return;
    }

    if (ExpertsApiResult.listOfData.length === 0) {
        ExpertsContainer.innerHTML = `<div class="col-12">${LiaqatiCatalog.renderNoResultCard("resetExpertsSearch()")}</div>`;
    } else {
        ExpertsApiResult.listOfData.forEach((p) => RenderCards(p));
    }

    if (typeof RenderPagination === "function") {
        RenderPagination(ExpertsApiResult);
    }
}

document.addEventListener("DOMContentLoaded", function () {
    const nameEl = document.getElementById("name");
    const specEl = document.getElementById("selectSpecExpert");
    const formEl = document.getElementById("formExpertsSearch");

    if (formEl) {
        formEl.addEventListener("submit", function (e) {
            e.preventDefault();
            SearchExpertFun();
        });
    }
    if (nameEl) {
        nameEl.addEventListener("keydown", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                SearchExpertFun();
            }
        });
    }
    if (specEl) {
        specEl.addEventListener("change", SearchExpertFun);
    }

    getdata();
});

function RenderCards(Expert) {
    const esc = LiaqatiCatalog.escapeHtml;
    const card = document.createElement("div");
    card.className = "col p-3";

    const fullName = esc(Expert.fullName || "مدرب معتمد");
    const spec = esc(Expert.specialization || "أخصائي لياقة");
    const photo = esc(Expert.photo || "/Images/user.jpg");
    const profileUrl = `/Experts/ExpertProfile/${encodeURIComponent(Expert.id || "")}`;

    let social = "";
    const ig = sanitizeSocialUrl(Expert.instagram);
    const tw = sanitizeSocialUrl(Expert.twitter);
    const wa = sanitizeSocialUrl(Expert.whatsApp);

    if (ig) {
        social += `<a title="إنستغرام" target="_blank" rel="noopener noreferrer" class="btn social-media-icon border-0 p-1 text-white" href="${esc(ig)}"><i class="bi bi-instagram fs-6"></i></a>`;
    }
    if (tw) {
        social += `<a title="تويتر" target="_blank" rel="noopener noreferrer" class="btn social-media-icon border-0 p-1 text-white" href="${esc(tw)}"><i class="bi bi-twitter fs-6"></i></a>`;
    }
    if (wa) {
        social += `<a title="واتساب" target="_blank" rel="noopener noreferrer" class="btn social-media-icon border-0 p-1 text-white" href="${esc(wa)}"><i class="bi bi-whatsapp fs-6"></i></a>`;
    }

    const socialBadge = social
        ? `<div class="position-absolute top-0 end-0 m-2 px-2 py-1 rounded-pill d-flex gap-1" style="background: rgba(24, 16, 40, 0.55); backdrop-filter: blur(4px);">${social}</div>`
        : "";

    card.innerHTML = `
        <div class="card border-0 rounded-4 overflow-hidden shadow-sm h-100">
            <div class="position-relative overflow-hidden image-box" style="height: 250px">
                <a href="${profileUrl}" tabindex="-1">
                    <img src="${photo}" onerror="this.src='/Images/user.jpg'" class="card-img-top object-fit-cover w-100 h-100" alt="${fullName}" />
                </a>
                ${socialBadge}
            </div>
            <div class="card-body p-3 d-flex justify-content-between align-items-center gap-2">
                <div class="min-w-0">
                    <h6 class="card-title text-dark fw-bold mb-1 text-truncate">${fullName}</h6>
                    <p class="card-subtitle text-muted small mb-0 text-truncate">${spec}</p>
                </div>
                <a href="${profileUrl}" class="btn-brand btn-sm fw-bold px-3 py-2 text-nowrap text-decoration-none rounded-3">
                    البروفايل
                </a>
            </div>
        </div>`;

    ExpertsContainer.appendChild(card);
}

function RenderSkeletonCards() {
    ExpertsContainer.innerHTML = "";
    for (let i = 0; i < 8; i++) {
        const card = document.createElement("div");
        card.className = "col placeholder-wave p-3";
        card.innerHTML = `
            <div class="card border-0 rounded-4 overflow-hidden shadow-sm">
                <div class="placeholder w-100" style="height: 250px"></div>
                <div class="card-body p-3">
                    <div class="d-flex justify-content-between align-items-center gap-2">
                        <div class="w-50">
                            <span class="placeholder col-10 rounded d-block mb-2"></span>
                            <span class="placeholder col-7 rounded d-block"></span>
                        </div>
                        <span class="btn btn-brand disabled placeholder col-4 rounded-3"></span>
                    </div>
                </div>
            </div>`;
        ExpertsContainer.appendChild(card);
    }
}

function NextPage(JsonData) {
    if (JsonData && CurPage < JsonData.totalPages) {
        CurPage++;
        getdata();
    }
}

function PrevPage() {
    if (CurPage > 1) {
        CurPage--;
        getdata();
    }
}

function GetPage(index) {
    CurPage = parseInt(index, 10) || 1;
    getdata();
}

