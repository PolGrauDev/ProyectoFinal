document.addEventListener("DOMContentLoaded", () => {

    const input = document.getElementById("searchInput");
    const resultsBox = document.getElementById("searchResults");

    if (!input || !resultsBox) return;

    input.addEventListener("input", async () => {
        const q = input.value.trim();

        if (q.length < 2) {
            resultsBox.classList.add("d-none");
            resultsBox.innerHTML = "";
            return;
        }

        try {
            const res = await fetch(`/Buscar/Autocomplete?q=${encodeURIComponent(q)}`);
            const data = await res.json();
            console.log("Autocomplete data:", data); // <-- aquí

            let html = "";

            data.actividades.forEach(a => {
                html += `
    <div class="search-item" data-url="${a.url}" style="cursor:pointer;">
        <img src="${a.imagen}" class="me-2" style="width:40px;height:40px;object-fit:cover;border-radius:4px;">
        <div>
            <strong>${a.nombre}</strong>
            <div class="muted">Creado por ${a.anfitrion}</div>
        </div>
    </div>`;
            });

            data.usuarios.forEach(u => {
                html += `
    <div class="search-item" data-url="${u.url}" style="cursor:pointer;">
        <img src="${u.avatar}" class="me-2" style="width:40px;height:40px;object-fit:cover;border-radius:50%;">
        <div>
            <strong>${u.nombre}</strong>
            <div class="muted">Usuario</div>
        </div>
    </div>`;
            });


            resultsBox.innerHTML = html || `<div class="empty">Sin resultados</div>`;
            resultsBox.classList.remove("d-none");

        } catch (err) {
            console.error("Error al buscar:", err);
            resultsBox.innerHTML = `<div class="empty">Error al buscar</div>`;
            resultsBox.classList.remove("d-none");
        }
    });

    // Delegación de eventos: captura clicks sobre cualquier search-item
    resultsBox.addEventListener("click", e => {
        const item = e.target.closest(".search-item");
        if (item && item.dataset.url) {
            console.log("Redirigiendo a:", item.dataset.url); // <-- verificación
            window.location.href = item.dataset.url;
        }
    });

    // Ocultar resultados al hacer click fuera
    document.addEventListener("click", e => {
        if (!resultsBox.contains(e.target) && e.target !== input) {
            resultsBox.classList.add("d-none");
        }
    });
});
