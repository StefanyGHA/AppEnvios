using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppEnvios.Models
{
	[Table("EstadoEnvio")]
	public class EstadosEnvio
	{
		[Key]

		public int EstadoId { get; set; }

		[Required]
		public string nombreEstado { get; set; }

		[Required]
		public string descripcion { get; set; }


	}
}
