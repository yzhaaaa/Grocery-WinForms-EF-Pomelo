using System.ComponentModel.DataAnnotations;

namespace WinFormsApp1.Models
{
    public class UserT
    {
        [Key]
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}