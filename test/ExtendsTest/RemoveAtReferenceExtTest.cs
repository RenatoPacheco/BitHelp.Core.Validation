using BitHelp.Core.Validation.Extends;
using BitHelp.Core.Validation.Test.Resources;
using Xunit;

namespace BitHelp.Core.Validation.Test.ExtendsTest
{
    public class RemoveAtReferenceExtTest
    {
        private readonly ValidationNotification _notification = new();

        [Fact]
        public void Check_if_the_reference_has_been_removed_by_the_validationNotification()
        {
            SingleValues single = new()
            {
                Int = 100,
                IntNull = 100
            };

            _notification.Clear();
            _notification.MaxNumberIsValid(single, x => x.Int, 10);
            _notification.MaxNumberIsValid(single, x => x.IntNull, 10);

            Assert.Contains(_notification.Messages, x => x.Reference == nameof(single.Int));
            Assert.Contains(_notification.Messages, x => x.Reference == nameof(single.IntNull));

            _notification.RemoveAtReference<SingleValues>(x => x.Int);
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == nameof(single.Int));
            Assert.Contains(_notification.Messages, x => x.Reference == nameof(single.IntNull));

            _notification.RemoveAtReference<SingleValues>(x => x.IntNull);
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == nameof(single.Int));
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == nameof(single.IntNull));
        }

        [Fact]
        public void Check_if_the_reference_has_been_removed_by_the_expression_in_this_object()
        {
            SingleValues single = new()
            {
                Int = 100,
                IntNull = 100
            };

            _notification.Clear();
            _notification.MaxNumberIsValid(single, x => x.Int, 10);
            _notification.MaxNumberIsValid(single, x => x.IntNull, 10);

            Assert.Contains(_notification.Messages, x => x.Reference == nameof(single.Int));
            Assert.Contains(_notification.Messages, x => x.Reference == nameof(single.IntNull));

            _notification.RemoveAtReference(single, x => x.Int);
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == nameof(single.Int));
            Assert.Contains(_notification.Messages, x => x.Reference == nameof(single.IntNull));

            _notification.RemoveAtReference(single, x => x.IntNull);
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == nameof(single.Int));
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == nameof(single.IntNull));
        }

        [Fact]
        public void Check_if_the_reference_has_been_removed_by_the_expression_with_property_type()
        {
            SingleValues single = new()
            {
                Int = 100,
                IntNull = 100
            };

            _notification.Clear();
            _notification.MaxNumberIsValid(single, x => x.Int, 10);
            _notification.MaxNumberIsValid(single, x => x.IntNull, 10);

            _notification.RemoveAtReference<SingleValues, int>(x => x.Int);
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == nameof(single.Int));
            Assert.Contains(_notification.Messages, x => x.Reference == nameof(single.IntNull));
        }

        [Fact]
        public void Check_if_the_reference_has_been_removed_with_children_and_ignoring_case()
        {
            _notification.Clear();
            _notification.AddError("Parent", "Parent");
            _notification.AddError("Child", "Parent.Child");
            _notification.AddError("Sibling", "ParentSibling");
            _notification.AddError("Other", "Other");

            _notification.RemoveAtReference("PARENT");

            Assert.DoesNotContain(_notification.Messages, x => x.Reference == "Parent");
            Assert.DoesNotContain(_notification.Messages, x => x.Reference == "Parent.Child");
            Assert.Contains(_notification.Messages, x => x.Reference == "ParentSibling");
            Assert.Contains(_notification.Messages, x => x.Reference == "Other");
        }

        [Fact]
        public void Check_if_the_null_reference_removes_only_messages_without_reference()
        {
            _notification.Clear();
            _notification.AddError("Without reference");
            _notification.AddError("With reference", "Other");

            _notification.RemoveAtReference(null);

            Assert.DoesNotContain(_notification.Messages, x => x.Message == "Without reference");
            Assert.Contains(_notification.Messages, x => x.Message == "With reference");
        }

        [Fact]
        public void Check_if_the_reference_has_been_removed_by_the_iSelfValidation()
        {
            SingleValues single = new()
            {
                Int = 100,
                IntNull = 100
            };

            single.Notifications.Clear();
            single.MaxNumberIsValid(x => x.Int, 10);
            single.MaxNumberIsValid(x => x.IntNull, 10);

            Assert.Contains(single.Notifications.Messages, x => x.Reference == nameof(single.Int));
            Assert.Contains(single.Notifications.Messages, x => x.Reference == nameof(single.IntNull));

            single.RemoveAtReference(x => x.Int);
            Assert.DoesNotContain(single.Notifications.Messages, x => x.Reference == nameof(single.Int));
            Assert.Contains(single.Notifications.Messages, x => x.Reference == nameof(single.IntNull));

            single.RemoveAtReference(x => x.IntNull);
            Assert.DoesNotContain(single.Notifications.Messages, x => x.Reference == nameof(single.Int));
            Assert.DoesNotContain(single.Notifications.Messages, x => x.Reference == nameof(single.IntNull));
        }
    }
}
