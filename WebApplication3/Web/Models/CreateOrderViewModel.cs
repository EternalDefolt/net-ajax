using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Web.Models
{
    public class CreateOrderViewModel
    {
        [Required(ErrorMessage = "Укажите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        [Display(Name = "Email клиента")]
        public string CustomerEmail { get; set; } = "";

        public List<CreateOrderItemViewModel> Items { get; set; } = new();

        public List<ProductOptionViewModel> Products { get; set; } = new();
    }

    public class CreateOrderItemViewModel
    {
        [Required(ErrorMessage = "Укажите ProductId")]
        public Guid ProductId { get; set; }

        [Range(0, 1000, ErrorMessage = "Количество от 0 до 1000")]
        public int Quantity { get; set; }
    }

    public class ProductOptionViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
