using System.ComponentModel.DataAnnotations;

namespace AppEnvios.Models
{
	public class Destinatarios
	{
		[Key]

		public int DestinatarioId { get; set; }

		[Required]
		public string nombre { get; set; }

		[Required]

		public string telefono { get; set; }

		[Required]

		public string direccion { get; set; }

		[Required]

		public string ciudad { get; set; }

		[Required]

		public string pais { get; set; }

		

	}
}
