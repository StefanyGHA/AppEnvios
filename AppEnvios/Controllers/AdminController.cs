using AppEnvios.Data;
using AppEnvios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppEnvios.Controllers
{
	public class AdminController : Controller
	{
		private readonly AppEnviosDbContext _context;

		public AdminController(AppEnviosDbContext context)
		{
			_context = context;
		}


		// ===============================
		// LISTAR TODOS LOS ENVÍOS
		// ===============================
		public async Task<IActionResult> Index()
		{
			var envios = await _context.Envios
				.Include(e => e.Cliente)
				.Include(e => e.Destinatario)
				.Include(e => e.Estado)
				.ToArrayAsync();

			return View(envios);
		}

		// ===============================
		// CREATE
		// ===============================
		public IActionResult Create()
		{
			ViewBag.Clientes = _context.Clientes.ToList();
			ViewBag.Destinatarios = _context.Destinatarios.ToList();
			ViewBag.Estados = _context.EstadosEnvio.ToList();

			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Envios envio)
		{
			if (!ModelState.IsValid)
				return View(envio);

			envio.FechaEntrega = DateTime.Now;

			_context.Envios.Add(envio);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}

		// ===============================
		// EDIT
		// ===============================
		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null) return NotFound();

			var envio = await _context.Envios.FindAsync(id);
			if (envio == null) return NotFound();

			ViewBag.Clientes = _context.Clientes.ToList();
			ViewBag.Destinatarios = _context.Destinatarios.ToList();
			ViewBag.Estados = _context.EstadosEnvio.ToList();

			return View(envio);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Envios envio)
		{
			if (id != envio.Id) return NotFound();

			if (ModelState.IsValid)
			{
				try
				{
					_context.Update(envio);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!_context.Envios.Any(e => e.Id == envio.Id))
						return NotFound();
					else
						throw;
				}

				return RedirectToAction(nameof(Index));
			}

			return View(envio);
		}

		// ===============================
		// DELETE
		// ===============================
		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null) return NotFound();

			var envio = await _context.Envios
				.Include(e => e.Cliente)
				.Include(e => e.Estado)
				.FirstOrDefaultAsync(m => m.Id == id);

			if (envio == null) return NotFound();

			return View(envio);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var envio = await _context.Envios.FindAsync(id);

			if (envio != null)
			{
				_context.Envios.Remove(envio);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction(nameof(Index));
		}
	}
}

	