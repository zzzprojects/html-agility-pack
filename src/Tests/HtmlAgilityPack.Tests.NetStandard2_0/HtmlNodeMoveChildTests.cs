using Xunit;

namespace HtmlAgilityPack.Tests.NetStandard2_0
{
    public class HtmlNodeMoveChildTests
    {
        [Fact]
        public void MoveChild_FromAnotherDocument_SetsParentAndSiblings()
        {
            var source = Load("<ul><li id=\"a\">1</li><li id=\"b\">2</li></ul>");
            var target = Load("<ol><li id=\"c\">3</li></ol>");
            var ul = source.DocumentNode.FirstChild;
            var ol = target.DocumentNode.FirstChild;
            var moved = source.GetElementbyId("a");

            ol.MoveChild(moved);

            Assert.Same(ol, moved.ParentNode);
            Assert.Same(target.GetElementbyId("c"), moved.PreviousSibling);
            Assert.Null(moved.NextSibling);
            Assert.Same(moved, target.GetElementbyId("a"));
            Assert.Null(source.GetElementbyId("a"));
            Assert.Equal("<ul><li id=\"b\">2</li></ul>", source.DocumentNode.OuterHtml);
            Assert.Equal("<ol><li id=\"c\">3</li><li id=\"a\">1</li></ol>", target.DocumentNode.OuterHtml);
            Assert.Null(ul.FirstChild.PreviousSibling);
        }

        [Fact]
        public void MoveChild_WithinTheSameDocument_SetsParentAndKeepsId()
        {
            var document = Load("<div><p id=\"a\">1</p></div><section></section>");
            var section = document.DocumentNode.LastChild;
            var moved = document.GetElementbyId("a");

            section.MoveChild(moved);

            Assert.Same(section, moved.ParentNode);
            Assert.Same(moved, document.GetElementbyId("a"));
            Assert.Equal("<div></div><section><p id=\"a\">1</p></section>", document.DocumentNode.OuterHtml);
        }

        [Fact]
        public void MoveChildren_SetsParentAndSiblings()
        {
            var source = Load("<ul><li id=\"a\">1</li><li id=\"b\">2</li></ul>");
            var target = Load("<ol></ol>");
            var ol = target.DocumentNode.FirstChild;

            ol.MoveChildren(source.DocumentNode.FirstChild.ChildNodes);

            var a = target.GetElementbyId("a");
            var b = target.GetElementbyId("b");
            Assert.Same(ol, a.ParentNode);
            Assert.Same(ol, b.ParentNode);
            Assert.Same(b, a.NextSibling);
            Assert.Same(a, b.PreviousSibling);
            Assert.Equal("<ul></ul>", source.DocumentNode.OuterHtml);
            Assert.Equal("<ol><li id=\"a\">1</li><li id=\"b\">2</li></ol>", target.DocumentNode.OuterHtml);
        }

        private static HtmlDocument Load(string html)
        {
            var document = new HtmlDocument();
            document.LoadHtml(html);
            return document;
        }
    }
}
