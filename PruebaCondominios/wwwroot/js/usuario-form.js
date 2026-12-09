document.addEventListener("DOMContentLoaded", function () {
    const rawRol = document.getElementById("IdRol");
    const rolSelect = rawRol instanceof HTMLSelectElement ? rawRol : null;
    const listaCondominios = document.getElementById("listaCondominios");
    const mensajeAdministrador = document.getElementById("mensajeAdministrador");

    if (!rolSelect || !listaCondominios || !mensajeAdministrador) {
        return;
    }

    function actualizarCondominios() {
        if (!rolSelect || !listaCondominios || !mensajeAdministrador) {
            return;
        }

        const idx = rolSelect.selectedIndex;
        const opcionSeleccionada = idx >= 0 ? rolSelect.options.item(idx) : null;
        const textoRol = opcionSeleccionada && opcionSeleccionada.text
            ? opcionSeleccionada.text.trim().toLowerCase()
            : "";

        const esAdministrador = textoRol === "administrador";

        if (esAdministrador) {
            listaCondominios.style.display = "none";
            mensajeAdministrador.style.display = "block";

            const checkboxes = listaCondominios.querySelectorAll('input[type="checkbox"]');
            checkboxes.forEach(function (checkbox) {
                if (checkbox instanceof HTMLInputElement) {
                    checkbox.checked = false;
                }
            });
        } else {
            listaCondominios.style.display = "block";
            mensajeAdministrador.style.display = "none";
        }
    }

    rolSelect.addEventListener("change", actualizarCondominios);
    actualizarCondominios();
});