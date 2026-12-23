using Xunit;
using System;
using System.Globalization;
using BitHelp.Core.Validation.Helpers;
using BitHelp.Core.Validation.Test.Resources;

namespace BitHelp.Core.Validation.Test.Helpers
{
    public class TryParseTest
    {
        [Theory]
        [InlineData(EnumValue.Guid)]
        [InlineData("Guid")]
        [InlineData("3")]
        public void Check_to_enum_valid_without_ignore_case(object value)
        {
            bool result = TryParse.ToEnum(typeof(EnumValue), value, out object output);

            Assert.True(result);
            Assert.NotNull(output);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("guid")]
        [InlineData("Invalid")]
        [InlineData("99")]
        [InlineData(EnumDiffValue.Guid)]
        public void Check_to_enum_invalid_without_ignore_case(object value)
        {
            bool result = TryParse.ToEnum(typeof(EnumValue), value, out object output);

            Assert.False(result);
            Assert.Null(output);
        }

        [Fact]
        public void Check_to_enum_ignore_case_changes_the_result()
        {
            Assert.False(TryParse.ToEnum(typeof(EnumValue), "guid", false, out _));
            Assert.True(TryParse.ToEnum(typeof(EnumValue), "guid", true, out object output));
            Assert.Equal(EnumValue.Guid, output);
        }

        [Fact]
        public void Check_to_date_with_date_time_value()
        {
            DateTime value = new(2020, 1, 31, 10, 20, 30);

            bool result = TryParse.ToDate(value, CultureInfo.InvariantCulture, out DateTime output);

            Assert.True(result);
            Assert.Equal(value, output);
        }

        [Fact]
        public void Check_to_date_with_string_value()
        {
            bool result = TryParse.ToDate("2020-01-31", CultureInfo.InvariantCulture, out DateTime output);

            Assert.True(result);
            Assert.Equal(new DateTime(2020, 1, 31), output);
        }

        [Fact]
        public void Check_to_date_with_null_culture_uses_current_culture()
        {
            DateTime value = new(2020, 1, 31);
            string text = value.ToString(CultureInfo.CurrentCulture);

            bool result = TryParse.ToDate(text, null, out DateTime output);

            Assert.True(result);
            Assert.Equal(value, output);
        }

        [Fact]
        public void Check_to_date_with_invalid_string()
        {
            bool result = TryParse.ToDate("not a date", CultureInfo.InvariantCulture, out DateTime output);

            Assert.False(result);
            Assert.Equal(default, output);
        }

        [Fact]
        public void Check_to_date_with_null_value()
        {
            bool result = TryParse.ToDate(null, CultureInfo.InvariantCulture, out DateTime output);

            Assert.False(result);
            Assert.Equal(default, output);
        }
    }
}
