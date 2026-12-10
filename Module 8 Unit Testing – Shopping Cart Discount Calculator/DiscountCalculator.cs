namespace ShoppingAPI {
    public class DiscountCalculator {
        public decimal CalculateFinalPrice(decimal price, decimal discount) {
            if (price < 0) throw new ArgumentException("Price cannot be negative.");
            if (discount < 0 || discount > 100) throw new ArgumentException("Invalid discount.");
            return price - (price * discount / 100);
        }
    }
}