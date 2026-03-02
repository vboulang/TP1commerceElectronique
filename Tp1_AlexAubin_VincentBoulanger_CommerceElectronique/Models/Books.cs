namespace Tp1_CommerceElectronique.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; } 
        public string Category { get; set; }
        public int? VendorId { get; set; }
	}
}
