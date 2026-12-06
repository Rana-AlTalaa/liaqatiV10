
let lstprogramExercies = [];
var selectElement = document.getElementById("tableBodyApi");

var programid = document.getElementById("IdProg");
var progid = programid ? programid.value : "";

async function getprogramExercies(progid) {
    let result = [];
    if (!progid) return result;
    try {
        const response = await fetch(`/api/ProgramExercies/AllProgramExercies/${encodeURIComponent(progid)}`, {
            method: "GET",
        });

        if (response.ok) {
            result = await response.json();
        } else {
            console.error("Failed to fetch program exercises:", response.status);
        }
    } catch (err) {
        console.error(err);
    }

    return result;
}

async function getdata() {
    lstprogramExercies = await getprogramExercies(progid);
    if (selectElement) {
        selectElement.innerHTML = "";
        RenderSelect(selectElement);
    }
}

function RenderSelect(selectElement) {
    if (!selectElement) return;
    for (const element of lstprogramExercies) {
        const day = element.day ?? element.Day ?? "";
        const week = element.week ?? element.Week ?? "";
        let tr = document.createElement("tr");
        tr.innerHTML =
            `
        <td>${day} اليوم </td>
        <td>${week} الاسبوع</td>
        <td></td>
            `;
        selectElement.appendChild(tr);
    }
}

async function addProgExerForm(data) {
    try {
        const response = await fetch("/api/ProgramExercies/AddProgramExercies", {
            method: "POST",
            body: data,
            headers: {
                'Content-type': 'application/json; charset=UTF-8',
            }
        });

        let result = null;
        try {
            result = await response.json();
        } catch {
            result = null;
        }

        if ([200, 201, 202].indexOf(response.status) !== -1) {
            return { status: 'ok', data: result };
        }
        return { status: 'error', data: result };
    } catch (err) {
        console.error(err);
        return { status: 'error', data: null };
    }
}





