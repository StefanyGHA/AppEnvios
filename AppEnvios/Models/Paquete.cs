using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppEnvios.Models
{
	public class Paquete
	{

		[Key]
		public int PaqueteId { get; set; }

		[Required]
		public string peso { get; set; }

		// relacion inversa 
		public ICollection<Envios> Envios { get; set; }

	}
}
