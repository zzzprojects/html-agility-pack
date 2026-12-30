using Xunit;

namespace HtmlAgilityPack.Tests.NetStandard2_0
{
    public class HtmlEntityDeEntitizeTests
    {
        [Theory]
        // Invalid numeric entities must be left untouched; "&#foo;" used to become
        // "&##foo;".
        [InlineData("&#foo;", "&#foo;")]
        [InlineData("&#xGG;", "&#xGG;")]
        [InlineData("&#;", "&#;")]
        [InlineData("prefix &#foo; suffix", "prefix &#foo; suffix")]
        // Valid numeric entities keep decoding correctly.
        [InlineData("&#65;", "A")]
        [InlineData("&#x41;", "A")]
        // Named entities are unaffected.
        [InlineData("&amp;", "&")]
        [InlineData("&notreal;", "&notreal;")]
        public void DeEntitize_HandlesInvalidNumericEntitiesWithoutDuplicatingHash(string input, string expected)
        {
            Assert.Equal(expected, HtmlEntity.DeEntitize(input));
        }

        [Theory]
        // Code points above U+FFFF are written as a surrogate pair; "&#128077;"
        // used to be left as is.
        [InlineData("&#128077;", "👍")]
        [InlineData("&#x1F44D;", "👍")]
        [InlineData("&#X1f600; ok", "😀 ok")]
        [InlineData("a&#x10000;b", "a𐀀b")]
        [InlineData("&#x10FFFF;", "􏿿")]
        // Past the last code point it is still left untouched.
        [InlineData("&#x110000;", "&#x110000;")]
        [InlineData("&#1114112;", "&#1114112;")]
        public void DeEntitize_DecodesCodePointsAboveBmp(string input, string expected)
        {
            Assert.Equal(expected, HtmlEntity.DeEntitize(input));
        }

        [Theory]
        // Browsers decode these without the ';' too; they used to be left as is.
        [InlineData("Copyright &copy 2026&nbsp", "Copyright \u00A9 2026\u00A0")]
        [InlineData("&nbsp&nbsp|&nbsp", "\u00A0\u00A0|\u00A0")]
        [InlineData("cr&eacute, 1 &lt 2 &amp 3 &gt 2, &quothi&quot", "cr\u00E9, 1 < 2 & 3 > 2, &quothi\"")]
        [InlineData("Fish&#8217s &#8594&#x2192 &#128077!", "Fish\u2019s \u2192\u2192 \U0001F44D!")]
        [InlineData("/a?b=1&copy&c=2", "/a?b=1\u00A9&c=2")]
        // Followed by '=', a letter or a digit it is the name of a parameter or a longer word.
        [InlineData("/a?b=1&copy=2&region=3&sect2=4", "/a?b=1&copy=2&region=3&sect2=4")]
        [InlineData("&copyright &notreal", "&copyright &notreal")]
        // These names need the ';' in browsers as well.
        [InlineData("&hellip &euro &apos &hellip;", "&hellip &euro &apos \u2026")]
        // Not entities.
        [InlineData("AT&T, a & b &; &# &#x &#xZ &#foo &#1114112 &", "AT&T, a & b &; &# &#x &#xZ &#foo &#1114112 &")]
        public void DeEntitize_DecodesEntitiesWithoutSemicolonLikeBrowsers(string input, string expected)
        {
            Assert.Equal(expected, HtmlEntity.DeEntitize(input));
        }
    }
}
