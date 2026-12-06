async function getConsultations(data = {}) {
    try {
        const response = await fetch('/api/ConsultationApi/searchforCons', {
            method: "POST",
            mode: "cors",
            cache: "no-cache",
            credentials: "same-origin",
            headers: { "Content-Type": "application/json" },
            redirect: "follow",
            referrerPolicy: "no-referrer",
            body: JSON.stringify(data)
        });
        if (response.ok) {
            return await response.json();
        }
        console.error("Failed to fetch consultations:", response.status);
    } catch (error) {
        console.error(error);
    }
    return null;
}

