document.addEventListener("DOMContentLoaded", function () {

    const cantidad = document.getElementById("CantidadKg");
    const material = document.getElementById("IdMaterial");
    const resultado = document.getElementById("calculoPuntos");

    if (cantidad && material && resultado) {

        function calcularPuntos() {

            let kg = parseFloat(cantidad.value);

            let opcion =
                material.options[material.selectedIndex];

            let puntos = parseInt(
                opcion.getAttribute("data-puntos")
            );

            if (!isNaN(kg) && !isNaN(puntos) && kg > 0) {

                let total = Math.floor(kg * puntos);

                resultado.textContent =
                    "Puntos aproximados: " + total;
            }
            else {
                resultado.textContent =
                    "Puntos aproximados: 0";
            }
        }

        cantidad.addEventListener(
            "input",
            calcularPuntos
        );

        material.addEventListener(
            "change",
            calcularPuntos
        );
    }
});


function confirmarCanje() {

    return confirm(
        "¿Está seguro de que desea canjear esta recompensa?"
    );
}