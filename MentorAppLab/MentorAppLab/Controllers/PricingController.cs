using MentorAppLab.Data;
using MentorAppLab.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MentorAppLab.Controllers
{
    public class PricingController(MentorAppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var pricings = context.Pricings
                .Include(p => p.PricingServices)
                .ThenInclude(ps => ps.Service)
                .ToList();
            var services = context.Services.ToList();
            PricingVm pricingVm = new PricingVm
            {
                Pricings = pricings,
                Services = services
            };
            return View(pricingVm);
        }
    }
}
