using CashierSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace CashierSystem.Controllers
{
    public class VwCustomerSummariesController : Controller
    {
        private readonly CashierSystemContext _context;

        public VwCustomerSummariesController(CashierSystemContext context) 
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
