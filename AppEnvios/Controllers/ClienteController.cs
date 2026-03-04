using Microsoft.AspNetCore.Mvc;

namespace AppEnvios.Controllers
{
	public class ClienteController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
