using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppEnvios.Models
{
	public class Envios
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public int PaqueteId { get; set; }
		public Paquete Paquete { get; set; }

		[Required]
		public int ClienteId { get; set; }
		public Clientes Cliente { get; set; }

		[Required]
		public int DestinatarioId { get; set; }
		public Destinatarios Destinatario { get; set; }

		[Required]
		public int EstadoId { get; set; }
		public EstadosEnvio Estado { get; set; }

		public DateTime FechaEnvio { get; set; } = DateTime.Now;

		[Required]
		public DateTime FechaEntrega { get; set; }


	}
}
