using SPR421_Shop.Models;
using System.ComponentModel.DataAnnotations;

namespace SPR421_Shop.ViewModels
{
    public class UpdateProductVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Вкажіть назву категорії")]
        [MaxLength(50, ErrorMessage = "Максимальна довжина 50 символів")]
        public required string Name { get; set; }
        [Required(ErrorMessage = "Вкажіть назву категорії")]
        [MaxLength(50, ErrorMessage = "Максимальна довжина 50 символів")]
        public string? Description { get; set; }
        public double Price { get; set; }
        public string? Image { get; set; }
        public int Amount { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<Category> Categorys { get; set; } = [];

        public string ?OldName { get; set; }
    }
}
