using MentorAppLab.Models;

namespace MentorAppLab.ViewModels
{
    public class PricingVm
    {
         public List<Pricing> Pricings { get; set; } = null!;
         public List<Service> Services { get; set; } = null!;
    }
}
