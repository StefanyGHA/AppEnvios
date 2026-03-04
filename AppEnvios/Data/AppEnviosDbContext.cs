using AppEnvios.Models;
using Microsoft.EntityFrameworkCore;

namespace AppEnvios.Data
{
	public class AppEnviosDbContext : DbContext
	{
		public AppEnviosDbContext(DbContextOptions<AppEnviosDbContext> options)
		   : base(options) { }

		public DbSet<Clientes> Clientes { get; set; }

		public DbSet<Envios> Envios { get; set; }

		public DbSet<Destinatarios> Destinatarios { get; set; }

		public DbSet<EstadosEnvio> EstadosEnvio { get; set; }

		public DbSet<Paquete> Paquetes { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<EstadosEnvio>().ToTable("EstadoEnvio");
		}
	}

}
