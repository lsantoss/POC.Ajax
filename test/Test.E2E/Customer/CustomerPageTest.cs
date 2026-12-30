using Microsoft.Playwright;
using POC.Ajax.Controllers.Customer;
using POC.Ajax.Enums;
using POC.Ajax.Models.Customer;
using static Microsoft.Playwright.Assertions;

namespace POC.Ajax.Test.E2E.Customer;

[TestFixture]
[Category("E2E")]
internal class CustomerPageTest : BrowserTest
{
    [Test]
    [Description("Verifies that the customers added to the creation list are inserted and displayed in the list.")]
    public async Task Create_TwoCustomers_ShouldDisplayInList()
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync("Ana", "2000-01-02T03:04", Gender.Female);
        await ClickAsync("Add To List");
        await Expect(Page.Locator("#tbody-create-list tr")).ToHaveTextAsync(["Ana02/01/2000 03:04Female"]);

        await FillFormAsync("Bruno", "1985-11-30T22:15", Gender.Male);
        await ClickAsync("Add To List");
        await Expect(Page.Locator("#tbody-create-list tr")).ToHaveCountAsync(2);

        //Act
        await ClickAsync("Create");

        //Assert
        await ExpectToastAsync("Customer inserted successfully!");
        await Expect(Rows).ToHaveCountAsync(3);
        await Expect(Rows.Nth(1)).ToContainTextAsync("Ana");
        await Expect(Rows.Nth(1)).ToContainTextAsync("02/01/2000 03:04");
        await Expect(Rows.Nth(2)).ToContainTextAsync("Bruno");
    }

    [Test]
    [Description("Verifies that the edit form starts with the data of the customer, and that the new data is displayed in the list.")]
    public async Task Edit_ExistingCustomer_ShouldDisplayNewData()
    {
        //Arrange
        await ClickAsync("Edit");
        await Expect(Page.Locator("#Name")).ToHaveValueAsync("Existing");
        await FillFormAsync("Edited", "2001-02-03T04:05", Gender.Other);

        //Act
        await ClickAsync("Edit");

        //Assert
        await ExpectToastAsync("Customer edited successfully!");
        await Expect(Rows).ToHaveCountAsync(1);
        await Expect(Rows.First).ToContainTextAsync("Edited");
        await Expect(Rows.First).ToContainTextAsync("03/02/2001 04:05");
        await Expect(Rows.First).ToContainTextAsync("Other");
    }

    [Test]
    [Description("Verifies that the deleted customer is removed from the list.")]
    public async Task Delete_ExistingCustomer_ShouldRemoveFromList()
    {
        //Arrange
        await ClickAsync("Delete");
        await Expect(Page.Locator("#Name")).ToHaveValueAsync("Existing");

        //Act
        await ClickAsync("Delete");

        //Assert
        await ExpectToastAsync("Customer deleted successfully!");
        await Expect(Rows).ToHaveTextAsync(["No registered customer"]);
    }

    [Test]
    [Description("Verifies that the form without any value displays the message of each field in one toast, marks the fields, does not move the page and does not add the customer.")]
    public async Task Create_WithoutFields_ShouldDisplayMessages()
    {
        //Arrange
        string[] messages = ["The Name field is required.", "The Birth field is required.", "The Gender field is required."];
        await ClickAsync("Create New");
        await Expect(Page.Locator("#Name")).ToBeVisibleAsync();
        var positions = await GetPositionsAsync();

        //Act
        await ClickAsync("Add To List");

        //Assert
        await Expect(ValidationMessages).ToHaveTextAsync(messages);
        await Expect(InvalidFields).ToHaveCountAsync(3);
        await Expect(Page.Locator(".field-validation-error")).ToHaveTextAsync(messages);
        await Expect(Page.Locator("#Name")).ToBeFocusedAsync();
        await Expect(Page.Locator("#tbody-create-list tr")).ToHaveTextAsync(["No customers added to the list"]);
        await Expect(Button("Create")).ToBeDisabledAsync();
        Assert.That(await GetPositionsAsync(), Is.EqualTo(positions));
    }

    [Test]
    [Description("Verifies that an invalid value displays only the message of its field, marks only that field and does not add the customer.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.Create_InvalidField_ShouldDisplayMessage))]
    public async Task Create_InvalidField_ShouldDisplayMessage(string name, string birth, string gender, string expectedField, string expectedMessage)
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync(name, birth, gender);

        //Act
        await ClickAsync("Add To List");

        //Assert
        await Expect(ValidationMessages).ToHaveTextAsync([expectedMessage]);
        await Expect(InvalidFields).ToHaveCountAsync(1);
        await Expect(Page.Locator(expectedField)).ToHaveCSSAsync("border-top-color", "rgb(220, 53, 69)");
        await Expect(Button("Create")).ToBeDisabledAsync();
    }

    [Test]
    [Description("Verifies that the messages of a new attempt replace the previous ones, without accumulating toasts.")]
    public async Task Create_InvalidTwice_ShouldReplaceMessages()
    {
        //Arrange
        await ClickAsync("Create New");
        await ClickAsync("Add To List");
        await Expect(ValidationMessages).ToHaveCountAsync(3);
        await Page.Locator("#Name").FillAsync("Ana");

        //Act
        await ClickAsync("Add To List");

        //Assert
        await Expect(ValidationMessages).ToHaveTextAsync(["The Birth field is required.", "The Gender field is required."], new LocatorAssertionsToHaveTextOptions { Timeout = 1500 });
    }

    [Test]
    [Description("Verifies that a field is no longer marked as invalid when it is corrected.")]
    public async Task Create_FieldCorrected_ShouldUnmarkField()
    {
        //Arrange
        await ClickAsync("Create New");
        await ClickAsync("Add To List");
        await Expect(InvalidFields).ToHaveCountAsync(3);

        //Act
        await FillFormAsync("Ana", "2000-01-02T03:04", Gender.Female);

        //Assert
        await Expect(InvalidFields).ToHaveCountAsync(0);
    }

    [Test]
    [Description("Verifies that the fields cleared after a customer is added are not marked as invalid when the user goes through them.")]
    public async Task Create_FormCleared_ShouldNotMarkEmptyFields()
    {
        //Arrange
        await ClickAsync("Create New");
        await ClickAsync("Add To List");
        await Expect(InvalidFields).ToHaveCountAsync(3);
        await FillFormAsync("Ana", "2000-01-02T03:04", Gender.Female);
        await ClickAsync("Add To List");
        await Expect(Page.Locator("#Name")).ToHaveValueAsync(string.Empty);

        //Act
        await Page.Locator("#Name").FocusAsync();
        await Page.Locator("#Name").BlurAsync();

        //Assert
        await Expect(InvalidFields).ToHaveCountAsync(0);
    }

    [Test]
    [Description("Verifies that the form is still validated when it is opened again.")]
    public async Task Create_OpenedAgainWithoutFields_ShouldDisplayMessages()
    {
        //Arrange
        await ClickAsync("Create New");
        await ClickAsync("Back");
        await ClickAsync("Create New");

        //Act
        await ClickAsync("Add To List");

        //Assert
        await Expect(ValidationMessages).ToHaveCountAsync(3);
        await Expect(InvalidFields).ToHaveCountAsync(3);
    }

    [Test]
    [Description("Verifies that the edit form is kept, with the message displayed, when a field is empty.")]
    public async Task Edit_WithoutRequiredFields_ShouldDisplayMessage()
    {
        //Arrange
        await ClickAsync("Edit");
        await Page.Locator("#Name").FillAsync("");

        //Act
        await ClickAsync("Edit");

        //Assert
        await ExpectToastAsync("The Name field is required.");
        await Expect(Page.Locator("#Name")).ToBeVisibleAsync();
    }

    [Test]
    [Description("Verifies that the details have the data of the customer, and that the back button returns to the list.")]
    public async Task Details_ExistingCustomer_ShouldDisplayDataAndReturn()
    {
        //Act
        await ClickAsync("Details");

        //Assert
        await Expect(Page.Locator("#Name")).ToHaveValueAsync("Existing");
        await ClickAsync("Back");
        await Expect(Rows).ToHaveCountAsync(1);
    }

    [Test]
    [Description("Verifies that the fields that are only displayed cannot be edited.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.Form_DisplayedFields_ShouldBeDisabled))]
    public async Task Form_DisplayedFields_ShouldBeDisabled(string button, string[] expectedFields)
    {
        //Act
        await ClickAsync(button);
        await Expect(Page.Locator("#Id")).ToHaveValueAsync("1");

        //Assert
        var fields = await Page.Locator(".form-control:disabled").EvaluateAllAsync<string[]>("fields => fields.map(x => x.id)");
        Assert.That(fields, Is.EqualTo(expectedFields));
    }

    [Test]
    [Description("Verifies that a name with HTML is displayed as text, without being interpreted by the page.")]
    public async Task Create_NameWithHtml_ShouldDisplayAsText()
    {
        //Arrange
        const string name = "<b id='injected'>Ana</b>";
        await ClickAsync("Create New");
        await FillFormAsync(name, "2000-01-02T03:04", Gender.Female);

        //Act
        await ClickAsync("Add To List");

        //Assert
        await Expect(Page.Locator("#tbody-create-list td").First).ToHaveTextAsync(name);
        await Expect(Page.Locator("#injected")).ToHaveCountAsync(0);
    }

    [Test]
    [Description("Verifies that the creation list starts empty when the form is opened again.")]
    public async Task Create_OpenedAgain_ShouldStartWithEmptyList()
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync("Discarded", "2000-01-02T03:04", Gender.Female);
        await ClickAsync("Add To List");
        await ClickAsync("Back");

        //Act
        await ClickAsync("Create New");
        await FillFormAsync("Ana", "2000-01-02T03:04", Gender.Female);
        await ClickAsync("Add To List");
        await ClickAsync("Create");

        //Assert
        await Expect(Button("Create New")).ToBeVisibleAsync();
        await Expect(Rows).ToHaveCountAsync(2);
        await Expect(Rows.Nth(1)).ToContainTextAsync("Ana");
    }

    [Test]
    [Description("Verifies that a second click is ignored while the customers are being inserted.")]
    public async Task Create_ClickedTwice_ShouldInsertOnce()
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync("Ana", "2000-01-02T03:04", Gender.Female);
        await ClickAsync("Add To List");

        //Act
        await Button("Create").EvaluateAsync("button => { button.click(); button.click(); }");

        //Assert
        await ExpectToastAsync("Customer inserted successfully!");
        await Expect(Rows).ToHaveCountAsync(2);
    }

    [Test]
    [Description("Verifies that the edit form is kept, with the message of the server displayed, when the customer was deleted by someone else.")]
    public async Task Edit_CustomerDeletedMeanwhile_ShouldDisplayMessage()
    {
        //Arrange
        await ClickAsync("Edit");
        await Expect(Page.Locator("#Name")).ToHaveValueAsync("Existing");
        using var controller = new CustomerController();
        controller.Delete(((IEnumerable<CustomerViewModel>)controller.List().Model).Single());

        //Act
        await ClickAsync("Edit");

        //Assert
        await ExpectToastAsync("Customer not found!");
        await Expect(Page.Locator("#Name")).ToBeVisibleAsync();
    }

    [Test]
    [Description("Verifies that the message of an error response is displayed, and that the page can still be used.")]
    public async Task Delete_ErrorResponseWithMessage_ShouldDisplayMessage()
    {
        //Arrange
        await Page.RouteAsync("**/Customer/Delete", route => route.FulfillAsync(new RouteFulfillOptions
        {
            Status = 400,
            ContentType = "application/json",
            Body = """{ "success": false, "message": "Invalid request data!" }"""
        }));
        await ClickAsync("Delete");
        await Expect(Page.Locator("#Name")).ToHaveValueAsync("Existing");

        //Act
        await ClickAsync("Delete");

        //Assert
        await ExpectToastAsync("Invalid request data!");
        await ClickAsync("Back");
        await Expect(Rows).ToHaveCountAsync(1);
    }

    [Test]
    [Description("Verifies that the generic message is displayed when the server cannot be reached, and that the list is kept.")]
    public async Task Details_ServerUnreachable_ShouldDisplayGenericMessage()
    {
        //Arrange
        await Page.RouteAsync("**/Customer/Details/*", route => route.AbortAsync());

        //Act
        await ClickAsync("Details");

        //Assert
        await ExpectToastAsync("Sorry, an error occurred during your request.");
        await Expect(Rows).ToHaveCountAsync(1);
        await Expect(Page.Locator("#div-loader")).ToBeHiddenAsync();
    }

    [Test]
    [Description("Verifies that the message is removed from the page by its close button.")]
    public async Task Message_Closed_ShouldBeRemoved()
    {
        //Arrange
        await ClickAsync("Create New");
        await ClickAsync("Add To List");
        await Expect(ValidationMessages).ToHaveCountAsync(3);

        //Act
        await ClickAsync("Close");

        //Assert
        await Expect(Page.Locator("#toast-container .toast")).ToHaveCountAsync(0);
    }

    [Test]
    [Description("Verifies that the message is removed from the page by a click on it.")]
    public async Task Message_Clicked_ShouldBeRemoved()
    {
        //Arrange
        await ClickAsync("Create New");
        await ClickAsync("Add To List");
        await Expect(ValidationMessages).ToHaveCountAsync(3);

        //Act
        await Page.Locator("#toast-container .toast-body").ClickAsync();

        //Assert
        await Expect(Page.Locator("#toast-container .toast")).ToHaveCountAsync(0);
    }

    [Test]
    [Description("Verifies that the edit, details and delete buttons open the customer of their own row.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.List_SecondRow_ShouldOpenItsCustomer))]
    public async Task List_SecondRow_ShouldOpenItsCustomer(string button)
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel { Name = "Second", Birth = new DateTime(2000, 1, 2, 3, 4, 0), Gender = Gender.Male }]);
        await Page.ReloadAsync();

        //Act
        await Rows.Nth(1).GetByText(button).ClickAsync();

        //Assert
        await Expect(Page.Locator("#Id")).ToHaveValueAsync("2");
        await Expect(Page.Locator("#Name")).ToHaveValueAsync("Second");
    }

    [Test]
    [Description("Verifies that the message is displayed and the list is updated when the customer to open was deleted by someone else.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.List_CustomerDeletedMeanwhile_ShouldDisplayMessageAndUpdateList))]
    public async Task List_CustomerDeletedMeanwhile_ShouldDisplayMessageAndUpdateList(string button)
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Delete(((IEnumerable<CustomerViewModel>)controller.List().Model).Single());

        //Act
        await ClickAsync(button);

        //Assert
        await ExpectToastAsync("Customer not found!");
        await Expect(Rows).ToHaveTextAsync(["No registered customer"]);
    }

    [Test]
    [Description("Verifies that the customers added to the creation list are kept when the server rejects them, so that the user can try again.")]
    public async Task Create_ErrorResponse_ShouldKeepCreateList()
    {
        //Arrange
        await ClickAsync("Create New");
        await FillFormAsync("Ana", "2000-01-02T03:04", Gender.Female);
        await ClickAsync("Add To List");
        await Page.RouteAsync("**/Customer/Create", route => route.FulfillAsync(new RouteFulfillOptions { Status = 500 }));
        await ClickAsync("Create");
        await ExpectToastAsync("Sorry, an error occurred during your request.");
        await Expect(Page.Locator("#tbody-create-list td").First).ToHaveTextAsync("Ana");
        await Page.UnrouteAsync("**/Customer/Create");

        //Act
        await ClickAsync("Create");

        //Assert
        await Expect(Button("Create New")).ToBeVisibleAsync();
        await Expect(Rows).ToHaveCountAsync(2);
    }

    [Test]
    [Description("Verifies that an unexpected error is not hidden, and that the page can still be used after it.")]
    public async Task Action_UnexpectedError_ShouldReportErrorAndKeepWorking()
    {
        //Arrange
        await Button("Details").EvaluateAsync("button => button.dataset.action = 'unknown'");

        //Act
        await ClickAsync("Details");

        //Assert
        await ClickAsync("Create New");
        await Expect(Page.Locator("#Name")).ToBeVisibleAsync();
        Assert.That(PageErrors, Has.Count.EqualTo(1));
        PageErrors.Clear();
    }

    private ILocator Rows => Page.Locator("#div-container-crud tbody tr");

    private ILocator ValidationMessages => Page.Locator("#toast-container .toast-body > div");

    private ILocator InvalidFields => Page.Locator(".form-control.input-validation-error");

    private Task ExpectToastAsync(string message) => Expect(Page.Locator("#toast-container .toast-body")).ToHaveTextAsync(message);

    private Task<double[]> GetPositionsAsync() => Page.EvaluateAsync<double[]>("() => [...document.querySelectorAll('main .form-control, main .btn')].map(x => x.getBoundingClientRect().top + window.scrollY)");
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerPageTestCaseSource
{
    public static readonly object[] Create_InvalidField_ShouldDisplayMessage =
    [
        new object[] { "", "2000-01-02T03:04", "1", "#Name", "The Name field is required." },
        new object[] { "   ", "2000-01-02T03:04", "1", "#Name", "The Name field is required." },
        new object[] { "Ana", "", "1", "#Birth", "The Birth field is required." },
        new object[] { "Ana", "2000-01-02T03:04", "", "#Gender", "The Gender field is required." }
    ];

    public static readonly object[] Form_DisplayedFields_ShouldBeDisabled =
    [
        new object[] { "Edit", new[] { "Id" } },
        new object[] { "Details", new[] { "Id", "Name", "Birth", "Gender" } },
        new object[] { "Delete", new[] { "Id", "Name", "Birth", "Gender" } }
    ];

    public static readonly object[] List_SecondRow_ShouldOpenItsCustomer =
    [
        new object[] { "Edit" },
        new object[] { "Details" },
        new object[] { "Delete" }
    ];

    public static readonly object[] List_CustomerDeletedMeanwhile_ShouldDisplayMessageAndUpdateList =
    [
        new object[] { "Edit" },
        new object[] { "Details" },
        new object[] { "Delete" }
    ];
}
