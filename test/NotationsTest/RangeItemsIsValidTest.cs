using Xunit;
using System;
using BitHelp.Core.Validation.Notations;

namespace BitHelp.Core.Validation.Test.NotationsTest
{
    public class RangeItemsIsValidTest
    {
        [Theory]
        [InlineData(2, 2)]
        [InlineData(5, 5)]
        public void Check_maximum_equal_minimum_exception(int minimum, int maximum)
        {
            Assert.Throws<ArgumentException>(() => new RangeItemsIsValidAttribute(minimum, maximum));
        }

        [Theory]
        [InlineData(0, 3, "minimum")]
        [InlineData(2, 0, "maximum")]
        public void Check_less_than_one_exception(int minimum, int maximum, string paramName)
        {
            var exception = Assert.Throws<ArgumentException>(
                () => new RangeItemsIsValidAttribute(minimum, maximum));

            Assert.Equal(paramName, exception.ParamName);
        }

        [Fact]
        public void Check_maximum_less_than_minimum_exception()
        {
            Assert.Throws<ArgumentException>(() => new RangeItemsIsValidAttribute(3, 2));
        }

        [Fact]
        public void Check_valid_range_keeps_limits()
        {
            var attribute = new RangeItemsIsValidAttribute(1, 3);

            Assert.Equal(1, attribute.Minimum);
            Assert.Equal(3, attribute.Maximum);
        }
    }
}
