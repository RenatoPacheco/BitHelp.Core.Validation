using BitHelp.Core.Validation.Extends;
using BitHelp.Core.Validation.Test.Resources;
using System.Linq;
using Xunit;

namespace BitHelp.Core.Validation.Test.ExtendsTest
{
    public class AddNotificationExtTest
    {
        [Fact]
        public void Check_add_unauthenticated()
        {
            SingleValues single = new();

            single.AddUnauthenticatedNotification(x => x.Bool, "Message", "reference", new("Exception here"));

            ValidationMessage result = single.Notifications.Messages.Single();
            Assert.Equal(ValidationType.Unauthenticated, result.Type);
            Assert.Equal(ValidationCode.Unauthorized, result.Code);
            Assert.Equal("Message", result.Message);
            Assert.Equal("reference", result.Reference);
            Assert.Equal("Exception here", result.Exception.Message);
        }

        [Fact]
        public void Check_add_forbidden()
        {
            SingleValues single = new();

            single.AddForbiddenNotification(x => x.Bool, "Message", exception: new("Exception here"));

            ValidationMessage result = single.Notifications.Messages.Single();
            Assert.Equal(ValidationType.Forbidden, result.Type);
            Assert.Equal(ValidationCode.Forbidden, result.Code);
            Assert.Equal("Message", result.Message);
            Assert.Equal("Exception here", result.Exception.Message);
            Assert.True(single.HasForbiddenNotification(x => x.Bool));
        }

        [Fact]
        public void Check_add_empty()
        {
            SingleValues single = new();

            single.AddEmptyNotification(x => x.Bool, "Message");

            ValidationMessage result = single.Notifications.Messages.Single();
            Assert.Equal(ValidationType.Empty, result.Type);
            Assert.Equal(ValidationCode.NoContent, result.Code);
            Assert.Equal("Message", result.Message);
            Assert.True(single.HasEmptyNotification(x => x.Bool));
            Assert.True(single.Notifications.IsValid());
        }
    }
}
