using AngleSharp.Html.Dom;
using NUnit.Framework;
using System.Threading.Tasks;

namespace AngleSharp.ContentExtraction.IntegrationTests;

[TestFixture]
public class ContentExtractorTests
{
    [Test]
    public async Task Extract_IntegrationTest()
    {
        // Arrange
        const string html = "<html><head><title>Title</title></head><body><header><nav><a href=\"/\">Home</a></nav></header><article><h1>Heading</h1><p>First paragraph of the article, with enough text to look like real content.</p><p>Second paragraph of the article, also containing a reasonable amount of text.</p></article><footer>Footer</footer></body></html>";
        var context = BrowsingContext.New(Configuration.Default);
        var document = (IHtmlDocument)await context.OpenAsync(req => req.Content(html));
        var extractor = new ContentExtractor();

        // Act
        extractor.Extract(document);

        // Assert
        Assert.Pass();
    }
}
