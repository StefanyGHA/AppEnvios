using System.ComponentModel.DataAnnotations;

namespace AppEnvios.Models
{
	public class Clientes
	{

		[Key]

		public int ClienteId { get; set; }

		[Required]
		public string nombre { get; set; }

		[Required]

		public string telefono { get; set; }

		[Required]

		public string email { get; set; }

		[Required]

		public string password { get; set; }

		[Required]

		public string rol { get; set; }

		[Required]

		public string direccion { get; set; }

		[Required]

		public DateTime FechaRegistro { get; set; } = DateTime.Now;

		public ICollection<Envios> Envios { get; set; }

	}
}
