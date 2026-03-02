namespace Tp1_CommerceElectronique.Models
{ 
public class Order
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = "En cours";

	}

}
