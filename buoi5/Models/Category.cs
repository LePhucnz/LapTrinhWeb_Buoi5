using System.ComponentModel.DataAnnotations;

namespace buoi5.Models
{
    public class Category
    {
        
            public int CategoryId { get; set; }

            [Required]
            public string CategoryName { get; set; }

            public ICollection<Book> Books { get; set; }
        }
    }
