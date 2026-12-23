using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Xunit;

namespace BitHelp.Core.Validation.Test.ValidationCodeTest
{
    public class ValidationCodeTest
    {
        [Theory]
        [InlineData(ValidationCode.None, 0)]
        [InlineData(ValidationCode.Continue, 100)]
        [InlineData(ValidationCode.OK, 200)]
        [InlineData(ValidationCode.Created, 201)]
        [InlineData(ValidationCode.Accepted, 202)]
        [InlineData(ValidationCode.NoContent, 204)]
        [InlineData(ValidationCode.MovedPermanently, 301)]
        [InlineData(ValidationCode.NotModified, 304)]
        [InlineData(ValidationCode.BadRequest, 400)]
        [InlineData(ValidationCode.Unauthorized, 401)]
        [InlineData(ValidationCode.Forbidden, 403)]
        [InlineData(ValidationCode.NotFound, 404)]
        [InlineData(ValidationCode.Conflict, 409)]
        [InlineData(ValidationCode.UnprocessableContent, 422)]
        [InlineData(ValidationCode.TooManyRequests, 429)]
        [InlineData(ValidationCode.InternalServerError, 500)]
        [InlineData(ValidationCode.ServiceUnavailable, 503)]
        [InlineData(ValidationCode.NetworkAuthenticationRequired, 511)]
        public void Check_numeric_values_match_http_status(ValidationCode code, int expected)
        {
            Assert.Equal(expected, (int)code);
        }

        [Fact]
        public void Check_every_value_has_display_name()
        {
            foreach (ValidationCode code in Enum.GetValues(typeof(ValidationCode)))
            {
                DisplayAttribute attribute = typeof(ValidationCode)
                    .GetField(code.ToString())
                    .GetCustomAttributes(typeof(DisplayAttribute), false)
                    .Cast<DisplayAttribute>()
                    .SingleOrDefault();

                Assert.NotNull(attribute);
                Assert.False(string.IsNullOrWhiteSpace(attribute.Name), code.ToString());
            }
        }

        [Fact]
        public void Check_values_are_unique_and_in_http_ranges()
        {
            int[] values = Enum.GetValues(typeof(ValidationCode)).Cast<int>().ToArray();

            Assert.Equal(values.Length, values.Distinct().Count());
            Assert.All(values.Where(x => x != 0), x => Assert.InRange(x, 100, 599));
        }
    }
}
