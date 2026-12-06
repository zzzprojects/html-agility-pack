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
    }
}
