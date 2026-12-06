let lstExercises = [];

async function getExercise(SelectExercises) {
    var selectEl = document.getElementById(SelectExercises);
    let result = [];
    try {
        const response = await fetch("/api/ExerciseApi/AllExercise", { method: "GET" });
        if (response.ok) {
            result = await response.json();
        } else {
            console.error("Failed to fetch exercises:", response.status);
        }
    } catch (err) {
        console.error(err);
    }
    if (selectEl) selectEl.innerHTML = "";
    return result || [];
}

async function getdata(SelectExercises) {
    lstExercises = await getExercise(SelectExercises);
    RenderSelect(SelectExercises);
}

function RenderSelect(SelectExercises) {
    var xx = document.getElementById(SelectExercises);
    if (!xx) return;
    xx.innerHTML = "";

    for (var element of lstExercises) {
        let li = document.createElement("option");
        li.value = element.id;
        li.textContent = element.title;
        xx.appendChild(li);
    }
}

async function addProgExerForm(data) {
    try {
        const response = await fetch("/api/ProgramExercies/AddProgramExercies", {
            method: "POST",
            body: data,
            headers: {
                'Content-type': 'application/json; charset=UTF-8'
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
