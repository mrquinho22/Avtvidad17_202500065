using ControlAcademicoMvc.Models;
using ControlAcademicoMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControlAcademicoMvc.Controllers;

public class EstudianteController(EstudianteStore store) : Controller
{
    [HttpGet]
    public IActionResult Listar() => View(store.Listar());

    [HttpGet]
    public IActionResult Historial(int id)
    {
        var estudiante = store.BuscarPorCarne(id);
        return estudiante is null ? NotFound() : View(estudiante);
    }

    [HttpPost]
    public IActionResult Registrar([FromBody] Estudiante? nuevoEstudiante)
    {
        if (nuevoEstudiante is null ||
            nuevoEstudiante.Carne <= 0 ||
            string.IsNullOrWhiteSpace(nuevoEstudiante.Nombre))
        {
            return BadRequest(new { mensaje = "Datos del estudiante invalidos." });
        }

        var estudiante = store.Agregar(nuevoEstudiante);
        return Created($"/Estudiante/Historial/{estudiante.Carne}", estudiante);
    }
}
