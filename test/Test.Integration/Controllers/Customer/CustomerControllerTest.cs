using Microsoft.AspNetCore.Mvc.Testing;
using POC.Ajax.Controllers.Customer;
using POC.Ajax.Enums;
using POC.Ajax.Models.Customer;
using System.Net;
using System.Text;

namespace POC.Ajax.Test.Integration.Controllers.Customer;

[TestFixture]
[TestOf(typeof(CustomerController))]
[Category("Integration")]
internal class CustomerControllerTest
{
    private WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [SetUp]
    public void SetUp()
    {
        using var controller = new CustomerController();
        var customers = ((IEnumerable<CustomerViewModel>)controller.List().Model).ToList();

        foreach (var customer in customers)
            controller.Delete(customer);
    }

    [Test]
    [Description("Verifies that the home page has the title, the header, the footer with the current year and the empty list of customers.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Index_WithoutCustomers_ShouldReturnPageWithEmptyList))]
    public async Task Index_WithoutCustomers_ShouldReturnPageWithEmptyList(string url)
    {
        //Act
        var html = await _client.GetStringAsync(url);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("<title>POC.Ajax</title>"));
            Assert.That(html, Does.Match(@"(?s)<header>.*POC\.Ajax.*</header>"));
            Assert.That(html, Does.Match($@"(?s)<footer.*&copy; {DateTime.Now.Year} - POC\.Ajax.*</footer>"));
            Assert.That(html, Does.Contain("No registered customer"));
        }
    }

    [Test]
    [Description("Verifies that the list has the data of the customers, without the layout.")]
    public async Task List_OneCustomer_ShouldReturnCustomerWithoutLayout()
    {
        //Arrange
        await CreateCustomerAsync();

        //Act
        var html = await _client.GetStringAsync("/Customer/List");

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("Customer 1"));
            Assert.That(html, Does.Contain("20/05/1990 10:30"));
            Assert.That(html, Does.Contain("Female"));
            Assert.That(html, Does.Contain("data-action=\"show-edit\" data-id=\"1\""));
            Assert.That(html, Does.Not.Contain("No registered customer"));
            Assert.That(html, Does.Not.Contain("<title>"));
        }
    }

    [Test]
    [Description("Verifies that the list displays a customer without birth, with the date empty.")]
    public async Task List_CustomerWithoutBirth_ShouldReturnEmptyDate()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel { Name = "Customer 1", Gender = Gender.Female }]);

        //Act
        var html = await _client.GetStringAsync("/Customer/List");

        //Assert
        Assert.That(html, Does.Match(@"Customer 1\s*</td>\s*<td>\s*</td>\s*<td>\s*Female"));
    }

    [Test]
    [Description("Verifies that the create form has all the genders to choose from.")]
    public async Task Create_WithoutRequest_ShouldReturnFormWithGenders()
    {
        //Act
        var html = await _client.GetStringAsync("/Customer/Create");

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("New customer registration"));
            Assert.That(html, Does.Contain("""<option value="0">Male</option>"""));
            Assert.That(html, Does.Contain("""<option value="1">Female</option>"""));
            Assert.That(html, Does.Contain("""<option value="2">Other</option>"""));
        }
    }

    [Test]
    [Description("Verifies that the details, edit and delete pages have the data of the customer.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Get_ExistingId_ShouldReturnPageWithCustomer))]
    public async Task Get_ExistingId_ShouldReturnPageWithCustomer(string url, string expectedGender)
    {
        //Arrange
        await CreateCustomerAsync();

        //Act
        var html = await _client.GetStringAsync(url);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Match("id=\"Id\"[^>]* value=\"1\""));
            Assert.That(html, Does.Contain("value=\"Customer 1\""));
            Assert.That(html, Does.Contain("value=\"1990-05-20T10:30:00.000\""));
            Assert.That(html, Does.Contain(expectedGender));
            Assert.That(html, Does.Not.Contain("<title>"));
        }
    }

    [Test]
    [Description("Verifies that the details, edit and delete pages are not found when the customer does not exist.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Get_UnknownId_ShouldReturnNotFound))]
    public async Task Get_UnknownId_ShouldReturnNotFound(string url)
    {
        //Arrange
        await CreateCustomerAsync();

        //Act
        using var response = await _client.GetAsync(url);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("""{"success":false,"message":"Customer not found!"}"""));
        }
    }

    [Test]
    [Description("Verifies that a name with HTML is encoded in all the pages that display it.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Get_NameWithHtml_ShouldEncodeName))]
    public async Task Get_NameWithHtml_ShouldEncodeName(string url)
    {
        //Arrange
        using var response = await _client.PostAsJsonAsync("/Customer/Create", new[] { new CustomerViewModel { Name = "<script>alert(1)</script>", Birth = new DateTime(1990, 5, 20), Gender = Gender.Female } });

        //Act
        var html = await _client.GetStringAsync(url);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("&lt;script&gt;alert(1)&lt;/script&gt;"));
            Assert.That(html, Does.Not.Contain("<script>alert(1)"));
        }
    }

    [Test]
    [Description("Verifies that all the customers of the request are inserted, and that the response has the success message.")]
    public async Task Create_ManyCustomers_ShouldInsertAll()
    {
        //Arrange
        var customers = new[]
        {
            new CustomerViewModel { Name = "Ana", Birth = new DateTime(1990, 5, 20), Gender = Gender.Female },
            new CustomerViewModel { Name = "Bruno", Birth = new DateTime(1990, 5, 20), Gender = Gender.Male }
        };

        //Act
        using var response = await _client.PostAsJsonAsync("/Customer/Create", customers);

        //Assert
        var html = await _client.GetStringAsync("/Customer/List");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("""{"success":true,"message":"Customer inserted successfully!"}"""));
            Assert.That(html, Does.Match("(?s)data-id=\"1\".*data-id=\"2\""));
            Assert.That(html, Does.Match("(?s)Ana.*Bruno"));
        }
    }

    [Test]
    [Description("Verifies that the response is not found when the customer to edit or delete does not exist.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Post_UnknownCustomer_ShouldReturnNotFound))]
    public async Task Post_UnknownCustomer_ShouldReturnNotFound(string url)
    {
        //Act
        using var response = await _client.PostAsJsonAsync(url, new CustomerViewModel { Id = 1, Name = "Ana", Birth = new DateTime(1990, 5, 20), Gender = Gender.Female });

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("""{"success":false,"message":"Customer not found!"}"""));
        }
    }

    [Test]
    [Description("Verifies that the edited data is displayed in the list.")]
    public async Task Edit_ExistingCustomer_ShouldUpdateList()
    {
        //Arrange
        await CreateCustomerAsync();

        //Act
        using var response = await _client.PostAsJsonAsync("/Customer/Edit", new CustomerViewModel { Id = 1, Name = "Edited", Birth = new DateTime(1990, 5, 20), Gender = Gender.Other });

        //Assert
        var html = await _client.GetStringAsync("/Customer/List");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(html, Does.Contain("Edited"));
            Assert.That(html, Does.Not.Contain("Customer 1"));
        }
    }

    [Test]
    [Description("Verifies that the removed customer is not displayed in the list.")]
    public async Task Delete_ExistingCustomer_ShouldRemoveFromList()
    {
        //Arrange
        await CreateCustomerAsync();

        //Act
        using var response = await _client.PostAsJsonAsync("/Customer/Delete", new { id = 1 });

        //Assert
        var html = await _client.GetStringAsync("/Customer/List");
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(html, Does.Contain("No registered customer"));
        }
    }

    [Test]
    [Description("Verifies that a null or malformed body is a bad request with the message displayed to the user.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Post_InvalidBody_ShouldReturnBadRequest))]
    public async Task Post_InvalidBody_ShouldReturnBadRequest(string url, string body)
    {
        //Arrange
        using var content = new StringContent(body, Encoding.UTF8, "application/json");

        //Act
        using var response = await _client.PostAsync(url, content);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("""{"success":false,"message":"Invalid request data!"}"""));
        }
    }

    [Test]
    [Description("Verifies that customers with a missing or unknown value are rejected, including the valid ones of the same request.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Create_InvalidData_ShouldReturnBadRequest))]
    public async Task Create_InvalidData_ShouldReturnBadRequest(string body)
    {
        //Arrange
        using var content = new StringContent(body, Encoding.UTF8, "application/json");

        //Act
        using var response = await _client.PostAsync("/Customer/Create", content);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await _client.GetStringAsync("/Customer/List"), Does.Contain("No registered customer"));
        }
    }

    [Test]
    [Description("Verifies that an edit with a missing value is rejected, and that the customer does not change.")]
    public async Task Edit_InvalidData_ShouldReturnBadRequest()
    {
        //Arrange
        await CreateCustomerAsync();

        //Act
        using var response = await _client.PostAsJsonAsync("/Customer/Edit", new { id = 1, name = "Edited" });

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(await _client.GetStringAsync("/Customer/List"), Does.Contain("Customer 1"));
        }
    }

    private async Task CreateCustomerAsync()
    {
        var customer = new CustomerViewModel { Name = "Customer 1", Birth = new DateTime(1990, 5, 20, 10, 30, 0), Gender = Gender.Female };

        using var response = await _client.PostAsJsonAsync("/Customer/Create", new[] { customer });
        response.EnsureSuccessStatusCode();
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerControllerTestCaseSource
{
    public static readonly object[] Index_WithoutCustomers_ShouldReturnPageWithEmptyList =
    [
        new object[] { "/" },
        new object[] { "/Customer" },
        new object[] { "/Customer/Index" }
    ];

    public static readonly object[] Get_ExistingId_ShouldReturnPageWithCustomer =
    [
        new object[] { "/Customer/Details/1", "value=\"Female\"" },
        new object[] { "/Customer/Edit/1", """<option selected="selected" value="1">Female</option>""" },
        new object[] { "/Customer/Delete/1", "value=\"Female\"" }
    ];

    public static readonly object[] Get_UnknownId_ShouldReturnNotFound =
    [
        new object[] { "/Customer/Details/2" },
        new object[] { "/Customer/Edit/2" },
        new object[] { "/Customer/Delete/2" }
    ];

    public static readonly object[] Get_NameWithHtml_ShouldEncodeName =
    [
        new object[] { "/" },
        new object[] { "/Customer/List" },
        new object[] { "/Customer/Details/1" },
        new object[] { "/Customer/Edit/1" },
        new object[] { "/Customer/Delete/1" }
    ];

    public static readonly object[] Post_UnknownCustomer_ShouldReturnNotFound =
    [
        new object[] { "/Customer/Edit" },
        new object[] { "/Customer/Delete" }
    ];

    public static readonly object[] Post_InvalidBody_ShouldReturnBadRequest =
    [
        new object[] { "/Customer/Create", "null" },
        new object[] { "/Customer/Create", "[null]" },
        new object[] { "/Customer/Create", "{" },
        new object[] { "/Customer/Edit", "null" },
        new object[] { "/Customer/Edit", "{" },
        new object[] { "/Customer/Delete", "null" },
        new object[] { "/Customer/Delete", "{" }
    ];

    public static readonly object[] Create_InvalidData_ShouldReturnBadRequest =
    [
        new object[] { """[{ "birth": "2000-01-02T03:04", "gender": 1 }]""" },
        new object[] { """[{ "name": " ", "birth": "2000-01-02T03:04", "gender": 1 }]""" },
        new object[] { """[{ "name": "Ana", "gender": 1 }]""" },
        new object[] { """[{ "name": "Ana", "birth": "2000-01-02T03:04" }]""" },
        new object[] { """[{ "name": "Ana", "birth": "2000-01-02T03:04", "gender": 99 }]""" },
        new object[] { """[{ "name": "Ana", "birth": "2000-01-02T03:04", "gender": 1 }, { "name": "Bruno" }]""" }
    ];
}
