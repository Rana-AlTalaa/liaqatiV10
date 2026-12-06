


let lstHealthy = [];

async function getHealthy(Healthy) {
    var item = document.getElementById(Healthy);
    let result = [];
    try {
        const response = await fetch("/api/HealthyApi/AllHealthyRecipe", {
            method: "GET",
        });
        if (response.ok) {
            result = await response.json();
        } else {
            console.error("Failed to fetch recipes:", response.status);
        }
    } catch (err) {
        console.error(err);
    }
    if (item) {
        item.innerHTML = "";
    }
    return result;
}


async function getdataHealty(Healthy) {
    var item = document.getElementById(Healthy);
    if (!item) return;
    lstHealthy = await getHealthy(Healthy);
    RenderSelect(Healthy);
}


function RenderSelect(Healthy) {
    var item = document.getElementById(Healthy);
    if (!item) return;
    item.innerHTML = "";

    for (const element of lstHealthy) {
        let li = document.createElement("option");
        li.value = element.id;
        li.textContent = element.title ?? "";
        item.appendChild(li);
    }

}

window.addEventListener("DOMContentLoaded", function () {
    if (document.getElementById("SelectHealthy")) {
        getdataHealty("SelectHealthy");
    }
});

