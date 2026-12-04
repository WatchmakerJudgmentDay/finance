using System.ComponentModel.DataAnnotations;
namespace Finance.Models
{
    public class PaymentType
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Зазначте чим здійснено оплату")]
        public string Name { get; set; } = "";
        public string? Comment { get; set; }
    }
}
