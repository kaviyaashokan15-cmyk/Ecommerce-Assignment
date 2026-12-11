using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator =
            new DiscountCalculator();
        [Fact]
        public void CalculateFinalPrice_With10PercentDiscount_Returns900()
         {
             // Arrange
             decimal originalPrice = 1000;
             decimal discountPercentage = 10;

             // Act
             decimal result = calculator.CalculateFinalPrice(
                 originalPrice, discountPercentage);

             // Assert
             Assert.Equal(900, result);
         }
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discountPercentage = 0;

            // Act
            decimal result = calculator.CalculateFinalPrice(
                originalPrice, discountPercentage);

            // Assert
            Assert.Equal(1000, result);

        }
        [Fact]
        public void CalculateFinalPrice_WithInvalidDiscount_ThrowsException()
        {
            // Arrange
            decimal originalPrice = 1000;
            decimal discountPercentage = 120;

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(
                    originalPrice, discountPercentage));
        }
    }
}