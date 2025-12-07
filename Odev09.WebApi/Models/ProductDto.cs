using System.ComponentModel.DataAnnotations;

namespace Odev09.WebApi.Models
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İsim zorunlu")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Range(1, 10000, ErrorMessage = "Fiyat 1-10000 arasında olmalı")]
        public decimal Price { get; set; }
    }
}