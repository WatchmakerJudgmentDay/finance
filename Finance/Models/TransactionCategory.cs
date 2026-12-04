using System.ComponentModel.DataAnnotations;
namespace Finance.Models
{
    public class TransactionCategory
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Зазначте назву категорії витрати")]
        public string Name { get; set; } = "";
        public string? Comment {get; set;}
    }
}
