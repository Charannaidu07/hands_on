using System;
using NUnit.Framework;
using HandsOn.Core.Services;

namespace HandsOn.Tests.Services
{
    [TestFixture]
    public class DiscountServiceTests
    {
        private DiscountService _discountService;

        [SetUp]
        public void SetUp()
        {
            _discountService = new DiscountService();
        }

        [Test]
        [TestCase(100.00, false, 0, 0.00, Description = "Regular customer, no longevity, low order value -> 0% discount")]
        [TestCase(100.00, true, 0, 10.00, Description = "VIP customer, no longevity -> 10% discount")]
        [TestCase(100.00, false, 3, 3.00, Description = "Regular customer, 3 years longevity -> 3% discount")]
        [TestCase(100.00, false, 10, 5.00, Description = "Regular customer, 10 years longevity -> Capped at 5% discount")]
        [TestCase(1000.00, false, 0, 50.00, Description = "Regular customer, high value order (>500) -> 5% discount")]
        [TestCase(1000.00, true, 10, 200.00, Description = "VIP customer + 10 years longevity + high value order -> 10%+5%+5% = 20% discount (Capped)")]
        [TestCase(2000.00, true, 20, 400.00, Description = "VIP + 20 years + high value -> 10%+5%+5% = 20% discount (Capped at maximum limit)")]
        public void CalculateDiscount_ValidInputs_ReturnsExpectedDiscount(
            double totalAmount, bool isVip, int yearsAsCustomer, double expectedDiscount)
        {
            // Act
            decimal actualDiscount = _discountService.CalculateDiscount(
                (decimal)totalAmount, isVip, yearsAsCustomer);

            // Assert
            Assert.That(actualDiscount, Is.EqualTo((decimal)expectedDiscount));
        }

        [Test]
        public void CalculateDiscount_NegativeTotalAmount_ThrowsArgumentException()
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                _discountService.CalculateDiscount(-50m, false, 5));

            Assert.That(ex.ParamName, Is.EqualTo("totalAmount"));
            Assert.That(ex.Message, Does.Contain("Total amount cannot be negative."));
        }

        [Test]
        public void CalculateDiscount_NegativeYearsAsCustomer_ThrowsArgumentException()
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                _discountService.CalculateDiscount(100m, false, -2));

            Assert.That(ex.ParamName, Is.EqualTo("yearsAsCustomer"));
            Assert.That(ex.Message, Does.Contain("Years as customer cannot be negative."));
        }
    }
}
