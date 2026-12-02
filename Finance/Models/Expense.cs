using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Finance.Models
{
    public class Expense
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Зазначте назву витрати")]
        [StringLength(32, ErrorMessage = "Задовга назва (більше 32 символів)")]
        public string Title { get; set; } = "";
        [StringLength(150, ErrorMessage = "Задовгий опис (більше 150 символів)")]
        public string? Comments { get; set; }

        [Required(ErrorMessage = "Зазначте суму витрати")]
        [Range(0,10000000,ErrorMessage ="Зазначте суму витрати в діапазоні від 0 до 10000000")]
        public decimal Amount { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd.MM.YYYY THH:mm}",ApplyFormatInEditMode=true)]
        public DateTime Time { get; set; }
        public PaymentType Payment {  get; set; }
        public ExpenseType Category { get; set; }
        public Transaction Transaction { get; set; }

    }
}
