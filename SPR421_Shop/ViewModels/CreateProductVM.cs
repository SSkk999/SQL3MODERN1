using SPR421_Shop.Models;
using System.ComponentModel.DataAnnotations;

namespace SPR421_Shop.ViewModels
{
    public class CreateProductVM
    {
        [Required(ErrorMessage = "Вкажіть назву товару")]
        [MaxLength(50, ErrorMessage = "Максимальна довжина 50 символів")]
        public string? Name { get; set; }
        [MaxLength(50, ErrorMessage = "Максимальна довжина 50 символів")]
        [Required(ErrorMessage = "Вкажіть назву опису")]
        public string? Description { get; set; }

        public double Price { get; set; }

        public int Amount { get; set; }
        public int CategoryId { get; set; }
        public IEnumerable<Category> Categories { get; set; } = [];
    }
}
