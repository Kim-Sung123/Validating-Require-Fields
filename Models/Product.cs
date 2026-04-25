using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Homework2.Models
{
    public class Product
    {
        [BindProperty]
        [Required(ErrorMessage ="ID required")]
        public int productId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Model required")]
        public string productModel { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Name required")]
        public string productName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "The field Price must be between 1 to 100")]
        [Range(1,100)]
        public int productPrice { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "The field Currency must be number")]
        public int productCurrency {  get; set; }

    }
}
