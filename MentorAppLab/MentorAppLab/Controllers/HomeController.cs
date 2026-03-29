using System.Diagnostics;
using MentorAppLab.Data;
using MentorAppLab.Models;
using MentorAppLab.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace MentorAppLab.Controllers
{
    public class HomeController(MentorAppDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var slider = await context.Sliders.FirstOrDefaultAsync();
            HomeVm homeVm = new HomeVm
            {
                Slider = slider
            };
            return View(homeVm);
        }

       
    }
}
