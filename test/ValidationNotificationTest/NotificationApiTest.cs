using Xunit;
using System;
using System.Linq;
using BitHelp.Core.Validation.Test.Resources;

namespace BitHelp.Core.Validation.Test.ValidationNotificationTest
{
    public class NotificationApiTest
    {
        private readonly ValidationNotification _notification = new();

        [Fact]
        public void Check_set_last_message_null_message_exception()
        {
            Assert.Throws<ArgumentNullException>(() => _notification.SetLastMessage(null, "Display"));
            Assert.Empty(_notification.LastMessage);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Check_set_last_message_blank_display_exception(string display)
        {
            var message = new ValidationMessage("Message here");

            Assert.Throws<ArgumentNullException>(() => _notification.SetLastMessage(message, display));
            Assert.Empty(_notification.LastMessage);
        }

        [Fact]
        public void Check_set_last_message_valid()
        {
            var message = new ValidationMessage("Message here");

            _notification.SetLastMessage(message, "Display");

            Assert.Same(message, Assert.Single(_notification.LastMessage));
            Assert.Equal("Display", _notification.LastDisplayName);
        }

        [Fact]
        public void Check_add_other_notification()
        {
            ValidationNotification other = new();
            other.AddError("First", "A");
            other.AddAlert("Second", "B");

            _notification.Clear();
            _notification.AddInfo("Existing");
            _notification.Add(other);

            Assert.Equal(3, _notification.Messages.Count);
            Assert.Equal("Existing", _notification.Messages[0].Message);
            Assert.Equal("First", _notification.Messages[1].Message);
            Assert.Equal("Second", _notification.Messages[2].Message);
            Assert.Equal(2, other.Messages.Count);
        }

        [Fact]
        public void Check_add_not_found_expression_with_property_type()
        {
            _notification.Clear();
            _notification.AddNotFound<SingleValues, bool?>(x => x.BoolNull, message: "Message here");

            ValidationMessage result = _notification.Messages.Single();

            Assert.Equal(nameof(SingleValues.BoolNull), result.Reference);
            Assert.Equal("Message here", result.Message);
            Assert.Equal(ValidationType.NotFound, result.Type);
        }

        [Fact]
        public void Check_any_type_error_empty()
        {
            _notification.Clear();

            Assert.False(_notification.AnyTypeError());
        }

        [Theory]
        [InlineData(ValidationType.Fatal, true)]
        [InlineData(ValidationType.Error, true)]
        [InlineData(ValidationType.Unauthorized, true)]
        [InlineData(ValidationType.NotFound, true)]
        [InlineData(ValidationType.Unauthenticated, true)]
        [InlineData(ValidationType.Forbidden, true)]
        [InlineData(ValidationType.Empty, false)]
        [InlineData(ValidationType.Alert, false)]
        [InlineData(ValidationType.Success, false)]
        [InlineData(ValidationType.Info, false)]
        public void Check_any_type_error_by_type(ValidationType type, bool expected)
        {
            _notification.Clear();
            _notification.Add(new ValidationMessage("Message here", "Reference", type));

            Assert.Equal(expected, _notification.AnyTypeError());
            Assert.Equal(expected, !_notification.IsValid());
        }
    }
}
