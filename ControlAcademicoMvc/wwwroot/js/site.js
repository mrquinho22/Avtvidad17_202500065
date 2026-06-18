const form = document.getElementById("registro-estudiante");
const resultado = document.getElementById("registro-resultado");

if (form && resultado) {
    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        const datos = {
            carne: Number(document.getElementById("carne").value),
            nombre: document.getElementById("nombre").value.trim(),
            promedio: Number(document.getElementById("promedio").value)
        };

        try {
            const response = await fetch("/Estudiante/Registrar", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(datos)
            });

            const payload = await response.json();
            resultado.hidden = false;

            if (!response.ok) {
                resultado.className = "status-box error mt-3";
                resultado.textContent = payload.mensaje ?? "No fue posible registrar el estudiante.";
                return;
            }

            resultado.className = "status-box success mt-3";
            resultado.innerHTML = `Estudiante registrado correctamente. <a href="/Estudiante/Historial/${payload.carne}">Ver historial</a>`;
            form.reset();
            setTimeout(() => window.location.reload(), 1200);
        } catch {
            resultado.hidden = false;
            resultado.className = "status-box error mt-3";
            resultado.textContent = "Error de red al intentar registrar el estudiante.";
        }
    });
}
