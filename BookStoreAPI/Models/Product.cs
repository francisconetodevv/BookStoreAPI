using BookStoreAPI.Enums;

namespace BookStoreAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public float Price { get; set; }
        public int QtyBook { get; set; }
        public BookCategory Category { get; set; }
        public string Image { get; set; }
    }
}
