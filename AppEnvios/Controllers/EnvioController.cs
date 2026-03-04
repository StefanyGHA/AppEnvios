using AppEnvios.Data;
using AppEnvios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppEnvios.Controllers
{
	public class EnvioController : Controller
	{
		private readonly AppEnviosDbContext _context;

		public EnvioController(AppEnviosDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
		var envios = await _context.Envios
	   .Include(e => e.Cliente)
	   .Include(e => e.Destinatario)
	   .Include(e => e.Estado)
	   .Include(e => e.Paquete)
	   .ToListAsync();

			return View(envios);
		}

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[HttpPost]

		public async Task<IActionResult> Create(Envios envios)
		{
			if (!ModelState.IsValid)
				return View(envios);

			_context.Envios.Add(envios);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));

		}

		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null) return NotFound();

			var envio = await _context.Envios.FindAsync(id);
			if (envio == null) return NotFound();

			return View(envio);

		}

		[HttpPost]
		[ValidateAntiForgeryToken]

		public async Task<IActionResult> Edit(int id, Envios envios)
		{
			if (id != envios.Id) return NotFound();

			if (ModelState.IsValid)
			{
				try
				{
					_context.Update(envios);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!_context.Envios.Any(e => e.Id == envios.Id))
						return NotFound();
					else
						throw;
				}

				return RedirectToAction(nameof(Index));

			}

			return View(envios);

		}

		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null) return NotFound();

			var juego = await _context.Envios
				.FirstOrDefaultAsync(m => m.Id == id);

			if (juego == null) return NotFound();

			return View(juego);

		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]

		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var envios = await _context.Envios.FindAsync(id);

			if (envios != null)
			{
				_context.Envios.Remove(envios);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction(nameof(Index));
		}
	}

}
