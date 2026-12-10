using System;
using System.Collections.Generic;
using System.Text;

namespace Module_8_Unit_Testing___Shopping_Cart_Discount_Calculator.ShoppingApp
{
    public class DiscountCalculator
    {
        public decimal CalculateFinalPrice(
            decimal originalPrice,
            decimal discountPercentage)
        {
            // Validate original price
            if (originalPrice < 0)
            {
                throw new ArgumentException(
                    "Price cannot be negative.");
            }

            // Validate discount percentage
            if (discountPercentage < 0 ||
                discountPercentage > 100)
            {
                throw new ArgumentException(
                    "Discount must be between 0 and 100.");
            }

            // Calculate discount amount
            decimal discountAmount =
                (originalPrice * discountPercentage) / 100;

            // Calculate final price
            return originalPrice - discountAmount;
        }
    }
}
