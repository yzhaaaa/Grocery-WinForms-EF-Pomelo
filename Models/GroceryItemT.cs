using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WinFormsApp1.Models
{
    public class GroceryItemT
    {
        [Key]
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string ProdName { get; set; }
        public double Price { get; set; }

        [ForeignKey("CategoryId")]
        public CategoryT Category { get; set; }
    }
}