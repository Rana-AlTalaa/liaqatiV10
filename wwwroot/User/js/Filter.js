var Filter = document.querySelector(".filter");
var contentFilter = document.querySelector(".content-filter");
var FilterHeader = document.querySelectorAll(".filter-header");
var filterClose = document.querySelector(".filter-close");
var btnToggleFilter = document.querySelector("#btnToggleFilter");

function toggleFilterPanel() {
    if (Filter) Filter.classList.toggle("d-none");
    if (contentFilter) contentFilter.classList.toggle("d-none");
}

if (filterClose) {
    filterClose.addEventListener("click", toggleFilterPanel);
}
if (btnToggleFilter) {
    btnToggleFilter.addEventListener("click", toggleFilterPanel);
}
FilterHeader.forEach((header) => {
    header.addEventListener("click", () => {
        if (window.innerWidth < 992) {
            if (header.nextElementSibling) {
                header.nextElementSibling.classList.toggle("d-none");
                header.nextElementSibling.classList.toggle("px-3");
            }
            if (contentFilter) contentFilter.classList.toggle("open");
        }
    });
});
