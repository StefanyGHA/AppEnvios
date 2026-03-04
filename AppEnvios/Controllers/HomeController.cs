using System.Diagnostics;
using AppEnvios.Data;
using AppEnvios.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppEnvios.Controllers
{
	public class HomeController : Controller
	{
		private readonly AppEnviosDbContext _context;

		public HomeController(AppEnviosDbContext context)
		{
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var Envios = await _context.Envios.ToListAsync();
			return View(Envios);
		}

		public IActionResult Privacy()
		{
			return View();
		}
	}
}
