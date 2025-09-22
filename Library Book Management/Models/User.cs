using System.ComponentModel.DataAnnotations;

namespace Library_Book_Management.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string UserName { get; set; }

        [StringLength(150)]
        public string Email { get; set; }
    }
}
