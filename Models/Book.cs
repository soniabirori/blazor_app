using System.ComponentModel.DataAnnotations;

namespace BlazorApp4CRUD.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
       
        public DateTime? Year { get; set; }
        [Required]
        public string Author { get; set; }

    }
}
