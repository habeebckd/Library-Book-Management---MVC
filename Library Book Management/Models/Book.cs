using System.ComponentModel.DataAnnotations;

namespace Library_Book_Management.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required, StringLength(150)]
        public string Author { get; set; }

        [StringLength(20)]
        public string ISBN { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
