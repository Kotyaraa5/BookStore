using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore.Models
{
    public class Book
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
        public int Quantity { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
    }
}

