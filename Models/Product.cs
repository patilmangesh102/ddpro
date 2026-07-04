using System.ComponentModel.DataAnnotations.Schema;

namespace ProductApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ProductDescription { get; set; }
        public string productcategory { get; set; }

        [NotMapped]
        public IFormFile Imagefile { get; set; }

        public string ImageUrl { get; set; }

    }
}
