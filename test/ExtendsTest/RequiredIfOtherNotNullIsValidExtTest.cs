using BitHelp.Core.Validation.Test.Resources;
using BitHelp.Core.Validation.Extends;
using Xunit;
using System.Linq;


namespace BitHelp.Core.Validation.Test.ExtendsTest
{
    public class RequiredIfOtherNotNullIsValidExtTest
    {
        private readonly ValidationNotification _notification = new();

        [Fact]
        public void Check_all_null_valid()
        {
            SingleValues single = new()
            {
                String = null,
                BoolNull = null
            };

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.True(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single, x => x.String, single.BoolNull);
            Assert.True(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(x => x.String, single.BoolNull);
            Assert.True(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.True(single.IsValid());
        }

        [Fact]
        public void Check_compara_null_valid()
        {
            SingleValues single = new()
            {
                String = string.Empty,
                BoolNull = null
            };

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.True(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single, x => x.String, single.BoolNull);
            Assert.True(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(x => x.String, single.BoolNull);
            Assert.True(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.True(single.IsValid());
        }

        [Fact]
        public void Check_all_not_null_valid()
        {
            SingleValues single = new()
            {
                String = string.Empty,
                BoolNull = true
            };

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.True(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single, x => x.String, single.BoolNull);
            Assert.True(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(x => x.String, single.BoolNull);
            Assert.True(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.True(single.IsValid());
        }


        [Fact]
        public void Check_value_null_invalid()
        {
            SingleValues single = new()
            {
                String = null,
                BoolNull = true
            };

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.False(_notification.IsValid());

            _notification.Clear();
            _notification.RequiredIfOtherNotNullIsValid(single, x => x.String, single.BoolNull);
            Assert.False(_notification.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(x => x.String, single.BoolNull);
            Assert.False(single.IsValid());

            single.Notifications.Clear();
            single.RequiredIfOtherNotNullIsValid(single.String, single.BoolNull);
            Assert.False(single.IsValid());
        }

        [Theory]
        [InlineData("String", ValidationType.Error)]
        [InlineData("STRING", ValidationType.Error)]
        [InlineData("String", ValidationType.Unauthorized)]
        public void Check_existing_error_on_same_reference_is_not_duplicated(string reference, ValidationType type)
        {
            SingleValues single = new() { String = null, BoolNull = true };

            _notification.Clear();
            _notification.Add(new ValidationMessage("Existing", reference, type));
            _notification.RequiredIfOtherNotNullIsValid(single, x => x.String, single.BoolNull);

            Assert.Single(_notification.Messages);
        }

        [Theory]
        [InlineData("String", ValidationType.Info)]
        [InlineData("Other", ValidationType.Error)]
        [InlineData(null, ValidationType.Error)]
        public void Check_existing_message_not_blocking_still_registers_error(string reference, ValidationType type)
        {
            SingleValues single = new() { String = null, BoolNull = true };

            _notification.Clear();
            _notification.Add(new ValidationMessage("Existing", reference, type));
            _notification.RequiredIfOtherNotNullIsValid(single, x => x.String, single.BoolNull);

            Assert.Equal(2, _notification.Messages.Count);
            Assert.Equal(nameof(SingleValues.String), _notification.Messages.Last().Reference);
        }

        [Theory]
        [InlineData(null, 1)]
        [InlineData("Other", 2)]
        public void Check_data_without_reference_only_blocked_by_message_without_reference(string reference, int total)
        {
            _notification.Clear();
            _notification.Add(new ValidationMessage("Existing", reference));
            _notification.RequiredIfOtherNotNullIsValid((string)null, true);

            Assert.Equal(total, _notification.Messages.Count);
        }
    }
}
