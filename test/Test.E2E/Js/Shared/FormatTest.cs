namespace POC.Ajax.Test.E2E.Js.Shared;

[TestFixture]
[Category("E2E")]
internal class FormatTest : BrowserTest
{
    [Test]
    [Description("Verifies that a date is formatted as dd/MM/yyyy HH:mm, with zeros on the left.")]
    [TestCaseSource(typeof(FormatTestCaseSource), nameof(FormatTestCaseSource.FormatDateTime_ValidDate_ShouldReturnFormattedDate))]
    public async Task FormatDateTime_ValidDate_ShouldReturnFormattedDate(string value, string expected)
    {
        //Act
        var result = await FormatDateTimeAsync(value);

        //Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    [Description("Verifies that an invalid date is formatted as an empty text.")]
    [TestCaseSource(typeof(FormatTestCaseSource), nameof(FormatTestCaseSource.FormatDateTime_InvalidDate_ShouldReturnEmpty))]
    public async Task FormatDateTime_InvalidDate_ShouldReturnEmpty(string value)
    {
        //Act
        var result = await FormatDateTimeAsync(value);

        //Assert
        Assert.That(result, Is.Empty);
    }

    private Task<string> FormatDateTimeAsync(string value) =>
        Page.EvaluateAsync<string>("async value => (await import('/js/shared/format.js')).formatDateTime(value)", value);
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class FormatTestCaseSource
{
    public static readonly object[] FormatDateTime_ValidDate_ShouldReturnFormattedDate =
    [
        new object[] { "2000-01-02T03:04", "02/01/2000 03:04" },
        new object[] { "1985-11-30T22:15", "30/11/1985 22:15" },
        new object[] { "2024-02-29T00:00", "29/02/2024 00:00" },
        new object[] { "2024-12-31T23:59", "31/12/2024 23:59" },
        new object[] { "0099-01-02T03:04", "02/01/0099 03:04" }
    ];

    public static readonly object[] FormatDateTime_InvalidDate_ShouldReturnEmpty =
    [
        new object[] { string.Empty },
        new object[] { "abc" },
        new object[] { "2000-13-01T00:00" }
    ];
}
