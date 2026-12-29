using static Microsoft.Playwright.Assertions;

namespace POC.Ajax.Test.E2E.Js.Customers;

[TestFixture]
[Category("E2E")]
internal class CreateListTest : BrowserTest
{
    [SetUp]
    public async Task OpenCreateForm()
    {
        await ClickAsync("Create New");
        await Expect(Page.Locator("#btn-create")).ToBeDisabledAsync();
    }

    [Test]
    [Description("Verifies that the first customer replaces the row of the empty list and enables the create button.")]
    public async Task AddToCreateList_FirstCustomer_ShouldReplaceEmptyRow()
    {
        //Act
        await RunAsync("list.addToCreateList({ name: 'Ana', birth: '2000-01-02T03:04', gender: 1 }, 'Female')");

        //Assert
        await Expect(Page.Locator("#tbody-create-list td")).ToHaveTextAsync(["Ana", "02/01/2000 03:04", "Female"]);
        await Expect(Page.Locator("#btn-create")).ToBeEnabledAsync();
    }

    [Test]
    [Description("Verifies that the customers are displayed and returned in the order in which they were added.")]
    public async Task AddToCreateList_ManyCustomers_ShouldKeepOrder()
    {
        //Act
        var names = await RunAsync("""
            list.addToCreateList({ name: "Ana", birth: "2000-01-02T03:04", gender: 1 }, "Female");
            list.addToCreateList({ name: "Bruno", birth: "2000-01-02T03:04", gender: 0 }, "Male");
            """);

        //Assert
        Assert.That(names, Is.EqualTo("Ana,Bruno"));
        await Expect(Page.Locator("#tbody-create-list td:first-child")).ToHaveTextAsync(["Ana", "Bruno"]);
    }

    [Test]
    [Description("Verifies that the list has no customers before the first one is added.")]
    public async Task GetCreateList_WithoutCustomers_ShouldReturnEmpty()
    {
        //Act
        var names = await RunAsync("");

        //Assert
        Assert.That(names, Is.Empty);
    }

    [Test]
    [Description("Verifies that the customers added before the reset are discarded.")]
    public async Task ResetCreateList_WithCustomers_ShouldDiscardCustomers()
    {
        //Act
        var names = await RunAsync("""
            list.addToCreateList({ name: "Ana", birth: "2000-01-02T03:04", gender: 1 }, "Female");
            list.resetCreateList();
            """);

        //Assert
        Assert.That(names, Is.Empty);
    }

    private Task<string> RunAsync(string script)
    {
        return Page.EvaluateAsync<string>($$"""
            async () => {
                const list = await import("/js/customers/create-list.js");
                {{script}}
                return list.getCreateList().map(customer => customer.name).join();
            }
            """);
    }
}
