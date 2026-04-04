namespace MentorAppLab.Models
{
    public class PricingServices
    {
        public int PricingId { get; set; }
        public int ServiceId { get; set; }
        public Pricing? Pricing { get; set; }
        public Service? Service { get; set; }
    }
}
