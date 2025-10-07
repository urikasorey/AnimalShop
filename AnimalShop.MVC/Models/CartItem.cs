namespace AnimalShop.MVC.Models
{
    public class CartItem
    {
        public Animal Animal { get; set; } = new Animal();
        public int Quantity { get; set; }
        public decimal TotalPrice => Animal.Price * Quantity;
    }
}
