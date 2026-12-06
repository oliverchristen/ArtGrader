using ArtGrader.Web.PhoneUpload;
using ArtGrader.Web.Services;

namespace ArtGrader.Web.Tests;

public class PageColorsTests
{
    [Fact]
    public void The_page_after_quitting_has_the_colours_of_the_theme()
    {
        var html = StoppedPage.Html(PageColors.Marker);

        Assert.Contains("--bg: #c6c8c7", html, StringComparison.Ordinal);
        Assert.Contains("--second: #6b3fa0", html, StringComparison.Ordinal);
    }

    [Fact]
    public void The_page_on_the_phone_has_the_colours_of_the_theme()
    {
        Assert.Contains(
            "--bg: #c6c8c7",
            PhonePage.Html("session", PhoneTarget.Works, PageColors.Marker),
            StringComparison.Ordinal
        );
        Assert.Contains(
            "--bg: #c9c7c1",
            PhonePage.Ended(PageColors.Spray),
            StringComparison.Ordinal
        );
    }
}
