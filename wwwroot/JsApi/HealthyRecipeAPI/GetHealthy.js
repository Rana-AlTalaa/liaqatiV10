
var forms = document.getElementById("FormProgramAdd");
var formSystem = document.getElementById("formProgramSystem");
var DivSystem = document.getElementById("DivSystem");
var SelectHealthy = document.getElementById("SelectHealthy");
var btnSave = document.getElementById("btnSave");
var IdMealEl = document.getElementById("IdMeal") || document.getElementById("IdProg");
var IdMeal = IdMealEl ? IdMealEl.value : "";

if (typeof getdataHealty === "function" && SelectHealthy) {
    getdataHealty("SelectHealthy");
}

function SaveProg() {
    if (DivSystem) DivSystem.classList = "container-lg my-5 d-block";
    if (btnSave) btnSave.hidden = true;
    if (forms) forms.submit();
}

var day = 1;
var week = 1;
var Exercies = [];
var Calend = [];

var selectLengthWeek = document.getElementById("selectLengthWeek");
var selectDays = document.getElementById("selectDays");
var BtnAddHealtyMeal = document.getElementById("BtnAddHealtyMeal");

if (BtnAddHealtyMeal) BtnAddHealtyMeal.addEventListener("click", AddDaysHealtyMeal);
if (selectLengthWeek) selectLengthWeek.addEventListener("change", selectLengthWeekFun);
if (selectDays) selectDays.addEventListener("change", selectDaysFun);
if (SelectHealthy) SelectHealthy.addEventListener("change", SelectExerciseFun);

function selectLengthWeekFun(event) {
    week = event.target.value;
}

function selectDaysFun(event) {
    day = event.target.value;
}

function SelectExerciseFun() {
    Exercies = [];
    if (!SelectHealthy) return;
    for (var option of SelectHealthy.options) {
        if (option.selected) {
            Exercies.push(option.value);
        }
    }
}

async function AddDaysHealtyMeal() {
    SelectExerciseFun();
    Calend.push({
        Day: day,
        Week: week,
        Exercies: [Exercies]
    });

    var currentMealId = IdMeal || (IdMealEl ? IdMealEl.value : "");
    var requests = Exercies.map((recipeId, idx) => {
        var payload = {
            Id: currentMealId + "_" + Date.now() + "_" + idx,
            isComplete: false,
            HealthyRecdpeId: recipeId,
            MealPlansId: currentMealId,
            Day: parseInt(day, 10) || 1,
            Week: parseInt(week, 10) || 1,
        };
        return addMealHealthyForm(JSON.stringify(payload));
    });

    await Promise.all(requests);
    if (formSystem) formSystem.submit();
}

function ShowMealHealthyModelEdit(modelid, dataObj) {
    let modelElm = document.getElementById(modelid);
    if (!modelElm) return;
    var myModal = new bootstrap.Modal(modelElm, {
        keyboard: false
    });

    modelElm.querySelectorAll('span.field-validation-error').forEach((el) => { el.innerHTML = ''; });

    if (dataObj) {
        const setVal = (selector, val) => {
            const el = modelElm.querySelector(selector);
            if (el) el.value = val ?? "";
        };
        setVal('#ExerciesprogramID', dataObj.Id ?? dataObj.id);
        setVal('#Exercies_ProgramsportsProgramId', dataObj.MealPlansId ?? dataObj.mealPlansId);
        setVal(modelElm.querySelector('#selectDaysEdit') ? '#selectDaysEdit' : '#selectDays', dataObj.Day ?? dataObj.day);
        setVal('#selectLength', dataObj.Week ?? dataObj.week);
        setVal('#Exercie', dataObj.HealthyRecdpeId ?? dataObj.healthyRecdpeId);

        if (typeof getdataHealty === "function" && SelectHealthy) {
            getdataHealty("SelectHealthy");
        }
    }

    myModal.toggle();
}



