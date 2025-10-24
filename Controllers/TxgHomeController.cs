using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using txg_231230756_de01.Models;

namespace txg_231230756_de01.Controllers
{
    public class TxgHomeController : Controller
    {
        
        private readonly ILogger<TxgHomeController> _logger;

        public TxgHomeController(ILogger<TxgHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.TxgName = "Tran Xuan Giap";
            ViewBag.Msv = "231230756";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
