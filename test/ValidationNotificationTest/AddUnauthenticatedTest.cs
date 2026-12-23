using Xunit;
using System;
using System.Linq;
using BitHelp.Core.Extend;
using System.Linq.Expressions;
using BitHelp.Core.Validation.Test.Resources;

namespace BitHelp.Core.Validation.Test.ValidationNotificationTest
{
    public class AddUnauthenticatedTest
    {
        private readonly ValidationNotification _notification = new();

        private static string GetReference<T>(Expression<Func<T, object>> expression)
        {
            return expression.PropertyPath();
        }

        private static string GetDisplay<T>(Expression<Func<T, object>> expression)
        {
            return expression.PropertyDisplay();
        }

        [Fact]
        public void Check_expression_default()
        {
            _notification.Clear();
            _notification.AddUnauthenticated<SingleValues>(x => x.BoolNull);

            string reference = GetReference<SingleValues>(x => x.BoolNull);
            ValidationMessage result = _notification.Messages.First();

            Assert.Equal(reference, result.Reference);
            Assert.Null(result.Exception);
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
        }

        [Fact]
        public void Check_expression_set_message()
        {
            _notification.Clear();
            _notification.AddUnauthenticated<SingleValues>(x => x.BoolNull, message: "Unauthenticated access.");

            ValidationMessage result = _notification.Messages.First();

            Assert.Equal("Unauthenticated access.", result.Message);
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
        }

        [Fact]
        public void Check_expression_set_message_with_display_name()
        {
            _notification.Clear();
            _notification.AddUnauthenticated<SingleValues>(x => x.BoolNull, message: "{0} message here");

            string display = GetDisplay<SingleValues>(x => x.BoolNull);
            string message = string.Format("{0} message here", display);
            ValidationMessage result = _notification.Messages.First();

            Assert.Equal(message, result.Message);
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
        }

        [Fact]
        public void Check_expression_set_reference()
        {
            _notification.Clear();
            _notification.AddUnauthenticated<SingleValues>(x => x.BoolNull, reference: "reference");

            ValidationMessage result = _notification.Messages.First();

            Assert.Equal("reference", result.Reference);
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
        }

        [Fact]
        public void Check_expression_set_exception()
        {
            _notification.Clear();
            _notification.AddUnauthenticated<SingleValues>(x => x.BoolNull, exception: new("Unauthenticated here"));

            ValidationMessage result = _notification.Messages.First();

            Assert.Equal("Unauthenticated here", result.Exception.Message);
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
        }

        [Fact]
        public void Check_default()
        {
            _notification.Clear();
            _notification.AddUnauthenticated("Message here");

            ValidationMessage result = _notification.Messages.First();

            Assert.Null(result.Reference);
            Assert.Equal("Message here", result.Message);
            Assert.Null(result.Exception);
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
        }

        [Fact]
        public void Check_setting_all_values()
        {
            _notification.Clear();
            _notification.AddUnauthenticated("Message here", reference: "reference", exception: new("Unauthenticated here"));

            ValidationMessage result = _notification.Messages.First();

            Assert.Equal("reference", result.Reference);
            Assert.Equal("Message here", result.Message);
            Assert.Equal("Unauthenticated here", result.Exception.Message);
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
        }

        [Fact]
        public void Check_code()
        {
            _notification.Clear();
            _notification.AddUnauthenticated("Message here");
            _notification.AddUnauthenticated<SingleValues>(x => x.BoolNull);
            _notification.AddUnauthenticated<SingleValues, bool?>(x => x.BoolNull);

            Assert.All(_notification.Messages, x => Assert.Equal(ValidationCode.Unauthorized, x.Code));
        }

        [Fact]
        public void Check_expression_default_message_is_not_valid()
        {
            _notification.Clear();
            _notification.AddUnauthenticated<SingleValues>(x => x.BoolNull);

            string display = GetDisplay<SingleValues>(x => x.BoolNull);
            string message = string.Format(BitHelp.Core.Validation.Resources.Resource.XNotValid, display);

            Assert.Equal(message, _notification.Messages.First().Message);
            Assert.False(_notification.IsValid());
        }
    }
}
