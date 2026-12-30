using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Xunit;

namespace HtmlAgilityPack.Tests.NetStandard2_0
{
    public class HtmlCommentXmlOutputTests
    {
        [Theory]
        // XML allows neither "--" inside a comment nor "-" as its last character.
        [InlineData("<!--- note --->", "- note - ")]
        [InlineData("<!-----Menu----->", " - - -Menu - - - ")]
        [InlineData("<!-- a---b -->", " a - - -b ")]
        [InlineData("<!----->", "- ")]
        // Comments that were already valid keep the same output.
        [InlineData("<!-- note -->", " note ")]
        [InlineData("<!-- a-b -->", " a-b ")]
        [InlineData("<!-- a- -->", " a- ")]
        [InlineData("<!-- a--b -->", " a - -b ")]
        [InlineData("<!---->", "")]
        public void OutputAsXml_WritesWellFormedComment(string comment, string expected)
        {
            var doc = new HtmlDocument { OptionOutputAsXml = true };
            doc.LoadHtml("<div>" + comment + "<p>text</p></div>");

            var saved = new StringWriter();
            doc.Save(saved);
            AssertComment(expected, saved.ToString());

            // XmlTextWriter throws on a comment that is not valid.
            var written = new StringWriter();
            doc.Save(new XmlTextWriter(written));
            AssertComment(expected, written.ToString());
        }

        [Fact]
        public void OutputAsHtml_KeepsCommentUnchanged()
        {
            const string html = "<div><!--- note ---><!-----Menu-----></div>";
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            doc.DocumentNode.FirstChild.SetAttributeValue("id", "a");

            Assert.Equal(html.Replace("<div>", "<div id=\"a\">"), doc.DocumentNode.OuterHtml);
        }

        private static void AssertComment(string expected, string xml)
        {
            var root = XDocument.Parse(xml).Root;

            Assert.Equal(expected, root.Nodes().OfType<XComment>().Single().Value);
            Assert.Equal("text", root.Element("p").Value);
        }
    }
}
