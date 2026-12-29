using static Microsoft.Playwright.Assertions;

namespace POC.Ajax.Test.E2E.Js.Customers;

[TestFixture]
[Category("E2E")]
internal class CustomerFormTest : BrowserTest
{
    [Test]
    [Description("Verifies that the customer has the data of the form, with the gender as a number and the name without the spaces around it.")]
    [TestCaseSource(typeof(CustomerFormTestCaseSource), nameof(CustomerFormTestCaseSource.ReadCustomer_FilledForm_ShouldReturnCustomer))]
    public async Task ReadCustomer_FilledForm_ShouldReturnCustomer(string name, string gender, string expected)
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync(name, "2000-01-02T03:04", gender);

        //Act
        var result = await CallAsync("readCustomer");

        //Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    [Description("Verifies that there is no customer when any of the fields is not filled in.")]
    [TestCaseSource(typeof(CustomerFormTestCaseSource), nameof(CustomerFormTestCaseSource.ReadCustomer_MissingField_ShouldReturnNull))]
    public async Task ReadCustomer_MissingField_ShouldReturnNull(string name, string birth, string gender)
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync(name, birth, gender);

        //Act
        var result = await CallAsync("readCustomer");

        //Assert
        Assert.That(result, Is.EqualTo("null"));
    }

    [Test]
    [Description("Verifies that the id of the edit and delete forms is read as a number.")]
    [TestCaseSource(typeof(CustomerFormTestCaseSource), nameof(CustomerFormTestCaseSource.ReadCustomerId_EachForm_ShouldReturnNumber))]
    public async Task ReadCustomerId_EachForm_ShouldReturnNumber(string button)
    {
        //Arrange
        await ClickAsync(button);
        await Expect(Page.Locator("#Id")).ToHaveValueAsync("1");

        //Act
        var result = await CallAsync("readCustomerId");

        //Assert
        Assert.That(result, Is.EqualTo("1"));
    }

    [Test]
    [Description("Verifies that the description of the gender is the text of the selected option.")]
    [TestCaseSource(typeof(CustomerFormTestCaseSource), nameof(CustomerFormTestCaseSource.ReadGenderDescription_EachGender_ShouldReturnText))]
    public async Task ReadGenderDescription_EachGender_ShouldReturnText(string gender, string expected)
    {
        //Arrange
        await ClickAsync("Create New");
        await Page.Locator("#Gender").SelectOptionAsync(gender);

        //Act
        var result = await CallAsync("readGenderDescription");

        //Assert
        Assert.That(result, Is.EqualTo($"\"{expected}\""));
    }

    [Test]
    [Description("Verifies that all the fields are empty after the form is cleared.")]
    public async Task ClearCustomerForm_FilledForm_ShouldClearFields()
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync("Ana", "2000-01-02T03:04", "1");

        //Act
        await CallAsync("clearCustomerForm");

        //Assert
        await Expect(Page.Locator("#Name")).ToHaveValueAsync(string.Empty);
        await Expect(Page.Locator("#Birth")).ToHaveValueAsync(string.Empty);
        await Expect(Page.Locator("#Gender")).ToHaveValueAsync(string.Empty);
    }

    private Task<string> CallAsync(string function) =>
        Page.EvaluateAsync<string>("async name => JSON.stringify((await import('/js/customers/customer-form.js'))[name]()) ?? ''", function);
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerFormTestCaseSource
{
    public static readonly object[] ReadCustomer_FilledForm_ShouldReturnCustomer =
    [
        new object[] { "Ana", "0", """{"name":"Ana","birth":"2000-01-02T03:04","gender":0}""" },
        new object[] { "  Ana Maria  ", "2", """{"name":"Ana Maria","birth":"2000-01-02T03:04","gender":2}""" }
    ];

    public static readonly object[] ReadCustomer_MissingField_ShouldReturnNull =
    [
        new object[] { "", "2000-01-02T03:04", "1" },
        new object[] { "   ", "2000-01-02T03:04", "1" },
        new object[] { "Ana", "", "1" },
        new object[] { "Ana", "2000-01-02T03:04", "" },
        new object[] { "", "", "" }
    ];

    public static readonly object[] ReadCustomerId_EachForm_ShouldReturnNumber =
    [
        new object[] { "Edit" },
        new object[] { "Delete" }
    ];

    public static readonly object[] ReadGenderDescription_EachGender_ShouldReturnText =
    [
        new object[] { "", "" },
        new object[] { "0", "Male" },
        new object[] { "1", "Female" },
        new object[] { "2", "Other" }
    ];
}
