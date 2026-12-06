
async function addMealHealthyForm(data) {
    try {
        const response = await fetch("/api/Mealhealthy/AddMealhealthy", {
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



