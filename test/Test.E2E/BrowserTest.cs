using Microsoft.Playwright;
using POC.Ajax.Controllers.Customer;
using POC.Ajax.Enums;
using POC.Ajax.Models.Customer;

namespace POC.Ajax.Test.E2E;

internal abstract class BrowserTest
{
    protected List<string> PageErrors { get; } = [];

    protected IPage Page { get; private set; }

    [SetUp]
    public async Task SetUp()
    {
        using var controller = new CustomerController();
        var customers = ((IEnumerable<CustomerViewModel>)controller.List().Model).ToList();

        foreach (var customer in customers)
            controller.Delete(customer);

        controller.Create([new CustomerViewModel { Name = "Existing", Birth = new DateTime(1990, 5, 20, 10, 30, 0), Gender = Gender.Female }]);

        PageErrors.Clear();
        Page = await BrowserSetUp.Browser.NewPageAsync(new BrowserNewPageOptions { BaseURL = BrowserSetUp.BaseUrl });
        Page.SetDefaultTimeout(10_000);
        Page.PageError += (_, error) => PageErrors.Add(error);

        await Page.GotoAsync("/");
    }

    [TearDown]
    public async Task TearDown()
    {
        await Page.CloseAsync();
        Assert.That(PageErrors, Is.Empty, "JavaScript errors in the page");
    }

    protected ILocator Button(string name) => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = name, Exact = true });

    protected Task ClickAsync(string button) => Button(button).ClickAsync();

    protected async Task FillFormAsync(string name, string birth, string gender)
    {
        await Page.Locator("#Name").FillAsync(name);
        await Page.Locator("#Birth").FillAsync(birth);
        await Page.Locator("#Gender").SelectOptionAsync(gender);
    }

    protected Task FillFormAsync(string name, string birth, Gender gender) => FillFormAsync(name, birth, ((int)gender).ToString());
}
