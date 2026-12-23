using Xunit;

namespace BitHelp.Core.Validation.Test.ValidationMessageTest
{
    public class TypeAndCodeTest
    {
        [Theory]
        [InlineData(ValidationType.Fatal, 0)]
        [InlineData(ValidationType.Error, 1)]
        [InlineData(ValidationType.Unauthorized, 2)]
        [InlineData(ValidationType.NotFound, 3)]
        [InlineData(ValidationType.Alert, 4)]
        [InlineData(ValidationType.Success, 5)]
        [InlineData(ValidationType.Info, 6)]
        [InlineData(ValidationType.Unauthenticated, 7)]
        [InlineData(ValidationType.Forbidden, 8)]
        [InlineData(ValidationType.Empty, 9)]
        public void Check_numeric_values_are_stable(ValidationType type, int expected)
        {
            Assert.Equal(expected, (int)type);
        }

        [Theory]
        [InlineData(ValidationType.Fatal, true)]
        [InlineData(ValidationType.Error, true)]
        [InlineData(ValidationType.Unauthorized, true)]
        [InlineData(ValidationType.Unauthenticated, true)]
        [InlineData(ValidationType.Forbidden, true)]
        [InlineData(ValidationType.NotFound, true)]
        [InlineData(ValidationType.Alert, false)]
        [InlineData(ValidationType.Success, false)]
        [InlineData(ValidationType.Info, false)]
        [InlineData(ValidationType.Empty, false)]
        public void Check_is_type_error_for_every_type(ValidationType type, bool expected)
        {
            Assert.Equal(expected, ValidationMessage.IsTypeError(type));
            Assert.Equal(expected, new ValidationMessage("Message", type).IsTypeError());
        }

        [Fact]
        public void Check_unknown_type_has_no_code_and_is_not_error()
        {
            ValidationType unknown = (ValidationType)99;
            ValidationMessage value = new("Message", unknown);

            Assert.Equal(ValidationCode.None, value.Code);
            Assert.False(value.IsTypeError());
        }

        [Fact]
        public void Check_code_follows_type_change()
        {
            ValidationMessage value = new("Message", ValidationType.Error);
            Assert.Equal(ValidationCode.BadRequest, value.Code);

            value.Type = ValidationType.Forbidden;

            Assert.Equal(ValidationCode.Forbidden, value.Code);
        }

        [Fact]
        public void Check_explicit_code_is_preserved()
        {
            ValidationMessage value = new("Message", ValidationType.Error)
            {
                Code = ValidationCode.Conflict
            };

            value.Type = ValidationType.Forbidden;

            Assert.Equal(ValidationCode.Conflict, value.Code);
        }

        [Fact]
        public void Check_clone_keeps_explicit_code()
        {
            ValidationMessage value = new("Message", ValidationType.Error)
            {
                Code = ValidationCode.Conflict
            };

            ValidationMessage clone = (ValidationMessage)value.Clone();

            Assert.Equal(ValidationCode.Conflict, clone.Code);
        }
    }
}
