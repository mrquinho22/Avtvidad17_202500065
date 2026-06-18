using ControlAcademicoMvc.Models;

namespace ControlAcademicoMvc.Services;

public class EstudianteStore
{
    private readonly List<Estudiante> _estudiantes =
    [
        new() { Carne = 2026012, Nombre = "Fernando Velasquez", Promedio = 91.5 },
        new() { Carne = 2026045, Nombre = "Maria Mercedes", Promedio = 84.0 }
    ];

    public IReadOnlyList<Estudiante> Listar() => _estudiantes
        .OrderBy(estudiante => estudiante.Carne)
        .ToList();

    public Estudiante? BuscarPorCarne(int carne) =>
        _estudiantes.FirstOrDefault(estudiante => estudiante.Carne == carne);

    public Estudiante Agregar(Estudiante estudiante)
    {
        _estudiantes.Add(estudiante);
        return estudiante;
    }
}
