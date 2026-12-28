using Xunit;
using System.Linq;
using System;
using BitHelp.Core.Validation.Extends;
using BitHelp.Core.Validation.Test.Resources;

namespace BitHelp.Core.Validation.Test.ExtendsTest
{
    public class RequiredIsValidExtTest
    {
        private readonly ValidationNotification _notification = new();

        [Theory]
        [InlineData("")]
        [InlineData(123)]
        [InlineData("abcd")]
        public void Check_value_is_valid(object value)
        {
            SingleValues single = new()
            {
                Object = value
            };

            _notification.Clear();
            _notification.RequiredIsValid(single.Object);
            Assert.True(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIsValid(single, x => x.Object);
            Assert.True(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(x => x.Object);
            Assert.True(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(single.Object);
            Assert.True(single.IsValid());
        }

        [Theory]
        [InlineData(null)]
        public void Check_value_not_is_valid(object value)
        {
            SingleValues single = new()
            {
                Object = value
            };

            _notification.Clear();
            _notification.RequiredIsValid(single.Object);
            Assert.False(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIsValid(single, x => x.Object);
            Assert.False(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(x => x.Object);
            Assert.False(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(single.Object);
            Assert.False(single.IsValid());
        }

        [Theory]
        [InlineData(123, 456)]
        [InlineData(123, "456")]
        [InlineData("", "")]
        public void Check_value_array_is_valid(params object[] value)
        {
            ArrayValues single = new()
            {
                Object = value
            };

            _notification.Clear();
            _notification.RequiredIsValid(single.Object);
            Assert.True(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIsValid(single, x => x.Object);
            Assert.True(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(x => x.Object);
            Assert.True(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(single.Object);
            Assert.True(single.IsValid());
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData(null, "abc")]
        public void Check_value_array_not_is_valid(params object[] value)
        {
            ArrayValues single = new()
            {
                Object = value
            };

            _notification.Clear();
            _notification.RequiredIsValid(single.Object);
            Assert.False(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIsValid(single, x => x.Object);
            Assert.False(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(x => x.Object);
            Assert.False(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(single.Object);
            Assert.False(single.IsValid());
        }

        [Fact]
        public void Check_empty_array__not_is_valid()
        {
            ArrayValues single = new()
            {
                Object = Array.Empty<object>()
            };

            _notification.Clear();
            _notification.RequiredIsValid(single.Object);
            Assert.False(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIsValid(single, x => x.Object);
            Assert.False(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(x => x.Object);
            Assert.False(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(single.Object);
            Assert.False(single.IsValid());
        }

        [Fact]
        public void Check_null_array_not_is_valid()
        {
            ArrayValues single = new()
            {
                Object = null
            };

            _notification.Clear();
            _notification.RequiredIsValid(single.Object);
            Assert.False(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIsValid(single, x => x.Object);
            Assert.False(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(x => x.Object);
            Assert.False(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIsValid(single.Object);
            Assert.False(single.IsValid());
        }

        [Theory]
        [InlineData(null, ValidationType.Error)]
        [InlineData("Object", ValidationType.Error)]
        [InlineData("OBJECT", ValidationType.Error)]
        [InlineData("Object", ValidationType.Fatal)]
        public void Check_existing_error_on_same_reference_is_not_duplicated(string reference, ValidationType type)
        {
            SingleValues single = new() { Object = null };

            _notification.Clear();
            _notification.Add(new ValidationMessage("Existing", reference, type));
            _notification.RequiredIsValid(single, x => x.Object);

            if (reference is null)
            {
                Assert.Equal(2, _notification.Messages.Count);
            }
            else
            {
                Assert.Single(_notification.Messages);
            }
        }

        [Fact]
        public void Check_existing_error_without_reference_blocks_value_without_reference()
        {
            _notification.Clear();
            _notification.Add(new ValidationMessage("Existing", (string)null));
            _notification.RequiredIsValid((object)null);

            Assert.Single(_notification.Messages);
        }

        [Theory]
        [InlineData("Object", ValidationType.Info)]
        [InlineData("Object", ValidationType.Alert)]
        [InlineData("Other", ValidationType.Error)]
        public void Check_existing_message_not_blocking_still_registers_error(string reference, ValidationType type)
        {
            SingleValues single = new() { Object = null };

            _notification.Clear();
            _notification.Add(new ValidationMessage("Existing", reference, type));
            _notification.RequiredIsValid(single, x => x.Object);

            Assert.Equal(2, _notification.Messages.Count);
            Assert.Equal(nameof(SingleValues.Object), _notification.Messages.Last().Reference);
        }
    }
}
