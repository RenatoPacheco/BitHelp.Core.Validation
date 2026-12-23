using Xunit;
using System;
using BitHelp.Core.Validation.Notations;
using BitHelp.Core.Validation.Test.Resources;

namespace BitHelp.Core.Validation.Test.NotationsTest
{
    public class BetweenEnumIsValidTest
    {
        private readonly Enum[] _options = new Enum[] { EnumValue.Guid, EnumValue.Enum };

        [Theory]
        [InlineData(null)]
        [InlineData(typeof(string))]
        [InlineData(typeof(int))]
        public void Check_type_not_enum_exception(Type type)
        {
            var exception = Assert.Throws<ArgumentException>(
                () => new BetweenEnumIsValidAttribute(type, _options));

            Assert.Equal("type", exception.ParamName);
        }

        [Fact]
        public void Check_options_null_exception()
        {
            var exception = Assert.Throws<ArgumentException>(
                () => new BetweenEnumIsValidAttribute(typeof(EnumValue), null));

            Assert.Equal("options", exception.ParamName);
        }

        [Fact]
        public void Check_options_empty_exception()
        {
            var exception = Assert.Throws<ArgumentException>(
                () => new BetweenEnumIsValidAttribute(typeof(EnumValue), Array.Empty<Enum>()));

            Assert.Equal("options", exception.ParamName);
        }

        [Fact]
        public void Check_options_with_other_enum_exception()
        {
            Enum[] options = { EnumValue.Guid, EnumDiffValue.Number };

            var exception = Assert.Throws<ArgumentException>(
                () => new BetweenEnumIsValidAttribute(typeof(EnumValue), options));

            Assert.Equal("options", exception.ParamName);
        }

        [Theory]
        [InlineData(EnumValue.Guid, true)]
        [InlineData(EnumValue.String, false)]
        [InlineData(null, true)]
        public void Check_attribute_is_valid(object value, bool expected)
        {
            var attribute = new BetweenEnumIsValidAttribute(typeof(EnumValue), _options);

            Assert.Equal(expected, attribute.IsValid(value));
        }
    }
}
