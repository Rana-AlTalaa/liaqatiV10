async function getUsers(data = {}) {
    try {
        const response = await fetch('/api/UserApi/searchforExperts', {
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
        console.error("Failed to fetch experts:", response.status);
    } catch (error) {
        console.error(error);
    }
    return null;
}

