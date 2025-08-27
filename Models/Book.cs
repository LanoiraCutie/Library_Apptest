using System.ComponentModel.DataAnnotations;

namespace Library_App.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(128, ErrorMessage = "Title character length must not exceed 128.")]
        public string Title { get; set; }
        [Required, StringLength(128, ErrorMessage = "Author character length must not exceed 128.")]
        public string Author { get; set; }
        [Required, Range(1, 2025)]
        public int PublishedYear { get; set; }
    }
}
