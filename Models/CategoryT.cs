using System.ComponentModel.DataAnnotations;

namespace WinFormsApp1.Models
{
    public class CategoryT
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
    }
}