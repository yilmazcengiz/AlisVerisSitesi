using System.ComponentModel.DataAnnotations;

namespace AlisVerisSitesi.Models
{
    public class Product
    {
        [Key]
        public int Product_Id { get; set; }
        public string Product_Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Product_Image { get; set; } = string.Empty;
        public decimal Product_Price { get; set; }
     
        public int SubCategory_Id { get; set; }
        public virtual SubCategory? SubCategory { get; set; }

        public string Product_Feature { get; set; } = string.Empty;
    }
}
