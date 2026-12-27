using Xunit;

namespace HtmlAgilityPack.Tests.NetStandard2_0
{
    public class HtmlNodeReplaceClassTests
    {
        [Theory]
        [InlineData("btn-primary btn my-btn", "btn-primary selected my-btn")]
        [InlineData("btn-primary", "btn-primary")]
        [InlineData("btn\tbtn-primary  btn", "selected\tbtn-primary  selected")]
        [InlineData("BTN btn", "BTN selected")]
        public void ReplaceClass_OnlyReplacesWholeClassNames(string classes, string expected)
        {
            var node = new HtmlDocument().CreateElement("button");
            node.SetAttributeValue("class", classes);

            node.ReplaceClass("selected", "btn");

            Assert.Equal(expected, node.GetAttributeValue("class", ""));
        }

        [Fact]
        public void ReplaceClass_ThrowsWhenOnlyAPartialMatchExists()
        {
            var node = new HtmlDocument().CreateElement("button");
            node.SetAttributeValue("class", "btn-primary");

            Assert.Throws<System.Exception>(() => node.ReplaceClass("selected", "btn", true));
        }

        [Fact]
        public void ReplaceClass_EmptyOldClassAddsTheNewClass()
        {
            var node = new HtmlDocument().CreateElement("button");
            node.ReplaceClass("selected", "");

            Assert.True(node.HasClass("selected"));
        }
    }
}
