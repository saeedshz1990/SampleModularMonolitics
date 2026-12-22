using SampleModularMonolitics.Shared.Domain.Exceptions;

namespace SampleModularMonolitics.UnitTest
{
    public class DomainStateExceptionTests
    {
        private static InvalidEntityStateException Make(params string[]? p) => new("Key", p);

        [Fact] public void Null_parameters_become_empty() => Assert.Empty(Make(null).Parameters);

        [Fact]
        public void FormatMessage_replaces_placeholders() =>
            Assert.Equal("فیلد نام الزامی است", Make("نام").FormatMessage("فیلد {0} الزامی است"));

        [Fact]
        public void FormatMessage_does_not_reprocess_parameter_values() =>
            Assert.Equal("a={1} b=y", Make("{1}", "y").FormatMessage("a={0} b={1}"));

        [Fact]
        public void Missing_parameter_keeps_placeholder() =>
            Assert.Equal("x {1}", Make("a").FormatMessage("x {1}"));

        [Fact]
        public void ToString_keeps_type_and_message() =>
            Assert.Contains("Key", Make().ToString());
    }
}
