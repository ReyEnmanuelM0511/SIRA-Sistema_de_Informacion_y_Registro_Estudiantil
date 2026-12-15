using System.ComponentModel.DataAnnotations;

namespace SIRA.Data.Models;

public class Estudiantes
{
	[Key]
	public int EstudianteId { get; set; }

	[Required(ErrorMessage = "Este campo es obligatorio")]
	public string Nombre { get; set; } = null!;

	[Required(ErrorMessage ="Este campo es obligatorio")]
	public int Matricula { get; set; }

	[Required(ErrorMessage = "Ingrese un dato valido")]
	public string Direccion { get; set; } = null!;
}
