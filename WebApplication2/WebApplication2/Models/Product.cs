using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 5)]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Prix en dinar :")]
        public float Price { get; set; }

        [Required]
        [Display(Name = "Quantité en unité :")]
        public int QteStock { get; set; }

        [Required]
        [Display(Name = "Category :")]
        public int CategoryId { get; set; }  // obligatoire

        public Category? Category { get; set; }  // navigation property nullable

        [Required]
        [Display(Name = "Image :")]
        public string Image { get; set; }
    }
}
