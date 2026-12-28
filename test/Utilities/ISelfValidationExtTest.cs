using Xunit;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using BitHelp.Core.Validation.Utilities;

namespace BitHelp.Core.Validation.Test.Utilities
{
    public class ISelfValidationExtTest
    {
        private readonly ValidationNotification _notification = new();

        [Fact]
        public void Check_register_error_with_text()
        {
            StructureToValidate data = new()
            {
                Value = "abc",
                Display = "Field name",
                Reference = "Parent.Field"
            };

            _notification.Clear();
            _notification.RegisterError(data, "The {0} is invalid");

            ValidationMessage result = _notification.Messages.Single();

            Assert.Equal("The Field name is invalid", result.Message);
            Assert.Equal("Parent.Field", result.Reference);
            Assert.Equal(ValidationType.Error, result.Type);
            Assert.Same(result, Assert.Single(_notification.LastMessage));
            Assert.Equal("Field name", _notification.LastDisplayName);
        }

        [Fact]
        public void Check_register_error_with_validation_attribute()
        {
            StructureToValidate data = new()
            {
                Value = null,
                Display = "Field name",
                Reference = "Field"
            };
            RequiredAttribute validation = new() { ErrorMessage = "{0} is mandatory" };

            _notification.Clear();
            _notification.RegisterError(data, validation);

            ValidationMessage result = _notification.Messages.Single();

            Assert.Equal("Field name is mandatory", result.Message);
            Assert.Equal("Field", result.Reference);
            Assert.Same(result, Assert.Single(_notification.LastMessage));
            Assert.Equal("Field name", _notification.LastDisplayName);
        }
    }
}
