namespace SimpleInterestApp.Models
{
    public class InterestModel
    {
        public decimal Principal { get; set; }
        public decimal Rate { get; set; }
        public decimal Time { get; set; }

        public decimal SimpleInterest => (Principal * Rate * Time) / 100;
    }
}
