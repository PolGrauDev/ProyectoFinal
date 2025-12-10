document.addEventListener("DOMContentLoaded", () => {

    const input = document.getElementById("searchInput");
    const resultsBox = document.getElementById("searchResults");

    if (!input || !resultsBox) return;

    input.addEventListener("input", async () => {
        const q = input.value.trim();

        if (q.length < 2) {
            resultsBox.classList.add("d-none");
            return;
        }

        const res = await fetch(`/Buscar/Autocomplete?q=${encodeURIComponent(q)}`);
        const data = await res.json();

        let html = "";

        data.actividades.forEach(a => {
            html += `
            <div class="search-item">
                <img src="${a.imagen}">
                <div>
                    <strong>${a.nombre}</strong>
                    <div class="muted">Creado por ${a.anfitrion}</div>
                </div>
            </div>`;
        });

        data.usuarios.forEach(u => {
            html += `
            <div class="search-item">
                <img src="${u.avatar}">
                <div>
                    <strong>${u.nombre}</strong>
                    <div class="muted">Usuario</div>
                </div>
            </div>`;
        });

        resultsBox.innerHTML = html || `<div class="empty">Sin resultados</div>`;
        resultsBox.classList.remove("d-none");
    });
});
