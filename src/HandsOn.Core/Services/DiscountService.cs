using System;

namespace HandsOn.Core.Services
{
    /// <summary>
    /// Business service for calculating customer discounts.
    /// Used to demonstrate standard NUnit testing techniques.
    /// </summary>
    public class DiscountService
    {
        public decimal CalculateDiscount(decimal totalAmount, bool isVip, int yearsAsCustomer)
        {
            if (totalAmount < 0)
                throw new ArgumentException("Total amount cannot be negative.", nameof(totalAmount));
            if (yearsAsCustomer < 0)
                throw new ArgumentException("Years as customer cannot be negative.", nameof(yearsAsCustomer));

            if (totalAmount == 0) return 0;

            decimal discountPercentage = 0;

            // 1. VIP discount
            if (isVip)
            {
                discountPercentage += 0.10m; // 10%
            }

            // 2. Loyalty discount (1% per year, max 5%)
            decimal loyaltyDiscount = Math.Min(yearsAsCustomer * 0.01m, 0.05m);
            discountPercentage += loyaltyDiscount;

            // 3. High value order discount (> $500 gets 5%)
            if (totalAmount > 500m)
            {
                discountPercentage += 0.05m;
            }

            // Cap maximum discount at 20%
            discountPercentage = Math.Min(discountPercentage, 0.20m);

            return totalAmount * discountPercentage;
        }
    }
}
