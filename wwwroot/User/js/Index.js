// var navbarContainer = document.querySelector(".navbar-container");
// window.onscroll = () => {
//   if (window.innerWidth > 992) {
//     navbarContainer.classList.toggle("bg-white", window.scrollY > 30);
//     navbarContainer.classList.toggle("shadow", window.scrollY > 30);
//   }
// };


//NiceSelect.bind(document.getElementById("MySelect"));
//var MySelect = document.getElementById("MySelect").addEventListener("change", () =>
//    alert(document.getElementById("MySelect").value)
//);

var navbarToggler = document.getElementById("navbarToggler");
var navbarCollapse = document.getElementById("navbarCollapse");
var blurDiv = document.querySelector(".blur-div");
var closeBtn = document.querySelector(".close");
navbarToggler.onclick = () => {
    navbarCollapse.classList.add("showNav");
    document.body.classList.add("disable-scroll");
    blurDiv.classList.add("blur");
};
closeBtn.onclick = () => {
    Rest();
};

// ============ زر «عرض المزيد» داخل البطاقات ============
// التوسيع/الطي عند الضغط (Event delegation يعمل حتى مع البطاقات المولّدة ديناميكياً)
document.addEventListener("click", (e) => {
    const btn = e.target.closest(".show-more-btn");
    if (!btn) return;
    const block = btn.closest(".show-more-block");
    if (!block) return;
    const expanded = block.classList.toggle("expanded");
    btn.textContent = expanded ? "عرض أقل" : "عرض المزيد";
});

// إخفاء الزر إن كان الوصف قصيراً ولا يحتاج قصّاً أصلًا
function initShowMoreButtons() {
    document.querySelectorAll(".show-more-block .card-text").forEach((p) => {
        const btn = p.closest(".show-more-block").querySelector(".show-more-btn");
        if (!btn) return;
        requestAnimationFrame(() => {
            // مع line-clamp: scrollHeight يمثل النص الكامل و clientHeight ارتفاع الأسطر المقصوصة
            if (p.scrollHeight <= p.clientHeight + 2) {
                btn.classList.add("hidden");
            }
        });
    });
}
if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", initShowMoreButtons);
} else {
    initShowMoreButtons();
}
function Rest() {
    navbarCollapse.classList.remove("showNav");
    document.body.classList.remove("disable-scroll");
    blurDiv.classList.remove("blur");
}
window.onresize = () => {
    Rest();
};