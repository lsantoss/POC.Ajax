using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POC.Ajax.Controllers.Customer;
using POC.Ajax.Enums;
using POC.Ajax.Models.Customer;
using System.Text.Json;

namespace POC.Ajax.Test.Unit.Controllers.Customer;

[TestFixture]
[TestOf(typeof(CustomerController))]
[Category("Unit")]
internal class CustomerControllerTest
{
    [SetUp]
    public void SetUp()
    {
        using var controller = new CustomerController();
        var customers = ((IEnumerable<CustomerViewModel>)controller.List().Model).ToList();

        foreach (var customer in customers)
            controller.Delete(customer);
    }

    [Test]
    [Description("Verifies that the view has no customers when none was inserted.")]
    public void Index_WithoutCustomers_ShouldReturnEmptyModel()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = (ViewResult)controller.Index();

        //Assert
        Assert.That(result.Model, Is.Empty);
    }

    [Test]
    [Description("Verifies that the view has the customers sorted by id, even after an edit changes their position.")]
    public void Index_ManyCustomers_ShouldReturnCustomersSortedById()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel(), new CustomerViewModel(), new CustomerViewModel()]);
        controller.Edit(new CustomerViewModel { Id = 1 });

        //Act
        var result = (ViewResult)controller.Index();

        //Assert
        Assert.That(((IEnumerable<CustomerViewModel>)result.Model).Select(x => x.Id), Is.EqualTo(new long[] { 1, 2, 3 }));
    }

    [Test]
    [Description("Verifies that the list has no customers when none was inserted.")]
    public void List_WithoutCustomers_ShouldReturnEmptyModel()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.List();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ViewName, Is.EqualTo("_List"));
            Assert.That(result.Model, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that the list has the customers sorted by id, even after an edit changes their position.")]
    public void List_ManyCustomers_ShouldReturnCustomersSortedById()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel(), new CustomerViewModel(), new CustomerViewModel()]);
        controller.Edit(new CustomerViewModel { Id = 1 });

        //Act
        var result = controller.List();

        //Assert
        Assert.That(((IEnumerable<CustomerViewModel>)result.Model).Select(x => x.Id), Is.EqualTo(new long[] { 1, 2, 3 }));
    }

    [Test]
    [Description("Verifies that the details have the customer of the given id.")]
    public void Details_ExistingId_ShouldReturnCustomer()
    {
        //Arrange
        using var controller = new CustomerController();
        var customer = new CustomerViewModel { Name = "Customer 2" };
        controller.Create([new CustomerViewModel { Name = "Customer 1" }, customer]);

        //Act
        var result = (PartialViewResult)controller.Details(2);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ViewName, Is.EqualTo("_Details"));
            Assert.That(result.Model, Is.SameAs(customer));
        }
    }

    [Test]
    [Description("Verifies that the response is not found when the id of the details does not exist.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Details_UnknownId_ShouldReturnNotFound))]
    public void Details_UnknownId_ShouldReturnNotFound(int id)
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel()]);

        //Act
        var result = (JsonResult)controller.Details(id);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Customer not found!"}"""));
        }
    }

    [Test]
    [Description("Verifies that the create form is returned without a customer.")]
    public void Create_WithoutRequest_ShouldReturnCreateForm()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.Create();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ViewName, Is.EqualTo("_Create"));
            Assert.That(result.Model, Is.Null);
        }
    }

    [Test]
    [Description("Verifies that no customer is inserted when the request is empty.")]
    public void Create_WithCustomerViewModelArray_EmptyRequest_ShouldNotInsert()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        controller.Create([]);

        //Assert
        Assert.That(controller.List().Model, Is.Empty);
    }

    [Test]
    [Description("Verifies that the first customer is inserted with its data and the id 1, ignoring the id of the request.")]
    public void Create_WithCustomerViewModelArray_FirstCustomer_ShouldInsertWithIdOne()
    {
        //Arrange
        using var controller = new CustomerController();
        var customer = new CustomerViewModel { Id = 50, Name = "Customer", Birth = new DateTime(1990, 5, 20), Gender = Gender.Female };

        //Act
        controller.Create([customer]);

        //Assert
        var inserted = (CustomerViewModel)((PartialViewResult)controller.Details(1)).Model;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(inserted.Id, Is.EqualTo(1));
            Assert.That(inserted.Name, Is.EqualTo("Customer"));
            Assert.That(inserted.Birth, Is.EqualTo(new DateTime(1990, 5, 20)));
            Assert.That(inserted.Gender, Is.EqualTo(Gender.Female));
        }
    }

    [Test]
    [Description("Verifies that many customers are inserted with sequential ids, in the order of the request.")]
    public void Create_WithCustomerViewModelArray_ManyCustomers_ShouldInsertWithSequentialIds()
    {
        //Arrange
        using var controller = new CustomerController();
        var customers = new[] { new CustomerViewModel(), new CustomerViewModel(), new CustomerViewModel() };

        //Act
        controller.Create(customers);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(customers.Select(x => x.Id), Is.EqualTo(new long[] { 1, 2, 3 }));
            Assert.That(controller.List().Model, Is.EqualTo(customers));
        }
    }

    [Test]
    [Description("Verifies that the new id follows the highest id, without using again the id of a removed customer.")]
    public void Create_WithCustomerViewModelArray_AfterDelete_ShouldInsertWithIdAfterHighest()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel(), new CustomerViewModel()]);
        controller.Delete(new CustomerViewModel { Id = 1 });
        var customer = new CustomerViewModel();

        //Act
        controller.Create([customer]);

        //Assert
        Assert.That(customer.Id, Is.EqualTo(3));
    }

    [Test]
    [Description("Verifies that the response of an insert has the success message.")]
    public void Create_WithCustomerViewModelArray_OneCustomer_ShouldReturnSuccess()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.Create([new CustomerViewModel()]);

        //Assert
        Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":true,"message":"Customer inserted successfully!"}"""));
    }

    [Test]
    [Description("Verifies that the response is a bad request and no customer is inserted when the request or any of its customers is null.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Create_WithCustomerViewModelArray_NullRequest_ShouldReturnBadRequest))]
    public void Create_WithCustomerViewModelArray_NullRequest_ShouldReturnBadRequest(CustomerViewModel[] request)
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.Create(request);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Invalid request data!"}"""));
            Assert.That(controller.List().Model, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that the response is a bad request and no customer is inserted when the data is not valid.")]
    public void Create_WithCustomerViewModelArray_InvalidModelState_ShouldReturnBadRequest()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.ModelState.AddModelError("[0].Name", "Required");

        //Act
        var result = controller.Create([new CustomerViewModel()]);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Invalid request data!"}"""));
            Assert.That(controller.List().Model, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that the edit form has the customer of the given id.")]
    public void Edit_WithInt_ExistingId_ShouldReturnCustomer()
    {
        //Arrange
        using var controller = new CustomerController();
        var customer = new CustomerViewModel { Name = "Customer 2" };
        controller.Create([new CustomerViewModel { Name = "Customer 1" }, customer]);

        //Act
        var result = (PartialViewResult)controller.Edit(2);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ViewName, Is.EqualTo("_Edit"));
            Assert.That(result.Model, Is.SameAs(customer));
        }
    }

    [Test]
    [Description("Verifies that the response is not found when the id of the edit form does not exist.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Edit_WithInt_UnknownId_ShouldReturnNotFound))]
    public void Edit_WithInt_UnknownId_ShouldReturnNotFound(int id)
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel()]);

        //Act
        var result = (JsonResult)controller.Edit(id);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Customer not found!"}"""));
        }
    }

    [Test]
    [Description("Verifies that the data of the customer is replaced, keeping its id and the other customers.")]
    public void Edit_WithCustomerViewModel_ExistingCustomer_ShouldUpdateCustomer()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel { Name = "Customer 1" }, new CustomerViewModel { Name = "Customer 2" }]);

        //Act
        controller.Edit(new CustomerViewModel { Id = 1, Name = "Edited", Birth = new DateTime(1990, 5, 20), Gender = Gender.Other });

        //Assert
        var customers = ((IEnumerable<CustomerViewModel>)controller.List().Model).ToList();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(customers.Select(x => x.Id), Is.EqualTo(new long[] { 1, 2 }));
            Assert.That(customers.Select(x => x.Name), Is.EqualTo(["Edited", "Customer 2"]));
            Assert.That(customers[0].Birth, Is.EqualTo(new DateTime(1990, 5, 20)));
            Assert.That(customers[0].Gender, Is.EqualTo(Gender.Other));
        }
    }

    [Test]
    [Description("Verifies that the customers do not change when the edited customer does not exist.")]
    public void Edit_WithCustomerViewModel_UnknownCustomer_ShouldNotChangeCustomers()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel { Name = "Customer 1" }]);

        //Act
        controller.Edit(new CustomerViewModel { Id = 2, Name = "Edited" });

        //Assert
        var customers = (IEnumerable<CustomerViewModel>)controller.List().Model;
        Assert.That(customers.Select(x => x.Name), Is.EqualTo(["Customer 1"]));
    }

    [Test]
    [Description("Verifies that the response of an edit has the success message.")]
    public void Edit_WithCustomerViewModel_ExistingCustomer_ShouldReturnSuccess()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel()]);

        //Act
        var result = controller.Edit(new CustomerViewModel { Id = 1 });

        //Assert
        Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":true,"message":"Customer edited successfully!"}"""));
    }

    [Test]
    [Description("Verifies that the response is not found when the customer to edit does not exist.")]
    public void Edit_WithCustomerViewModel_UnknownCustomer_ShouldReturnNotFoundMessage()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.Edit(new CustomerViewModel { Id = 1 });

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Customer not found!"}"""));
        }
    }

    [Test]
    [Description("Verifies that the response is a bad request when the customer to edit is null.")]
    public void Edit_WithCustomerViewModel_NullRequest_ShouldReturnBadRequest()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.Edit(null);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Invalid request data!"}"""));
        }
    }

    [Test]
    [Description("Verifies that the response is a bad request and the customer does not change when the data is not valid.")]
    public void Edit_WithCustomerViewModel_InvalidModelState_ShouldReturnBadRequest()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel { Name = "Customer 1" }]);
        controller.ModelState.AddModelError("Name", "Required");

        //Act
        var result = controller.Edit(new CustomerViewModel { Id = 1 });

        //Assert
        var customers = (IEnumerable<CustomerViewModel>)controller.List().Model;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Invalid request data!"}"""));
            Assert.That(customers.Select(x => x.Name), Is.EqualTo(["Customer 1"]));
        }
    }

    [Test]
    [Description("Verifies that the delete form has the customer of the given id.")]
    public void Delete_WithInt_ExistingId_ShouldReturnCustomer()
    {
        //Arrange
        using var controller = new CustomerController();
        var customer = new CustomerViewModel { Name = "Customer 2" };
        controller.Create([new CustomerViewModel { Name = "Customer 1" }, customer]);

        //Act
        var result = (PartialViewResult)controller.Delete(2);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ViewName, Is.EqualTo("_Delete"));
            Assert.That(result.Model, Is.SameAs(customer));
        }
    }

    [Test]
    [Description("Verifies that the response is not found when the id of the delete form does not exist.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Delete_WithInt_UnknownId_ShouldReturnNotFound))]
    public void Delete_WithInt_UnknownId_ShouldReturnNotFound(int id)
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel()]);

        //Act
        var result = (JsonResult)controller.Delete(id);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Customer not found!"}"""));
        }
    }

    [Test]
    [Description("Verifies that only the given customer is removed.")]
    public void Delete_WithCustomerViewModel_ExistingCustomer_ShouldRemoveCustomer()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel(), new CustomerViewModel()]);

        //Act
        controller.Delete(new CustomerViewModel { Id = 1 });

        //Assert
        var customers = (IEnumerable<CustomerViewModel>)controller.List().Model;
        Assert.That(customers.Select(x => x.Id), Is.EqualTo(new long[] { 2 }));
    }

    [Test]
    [Description("Verifies that no customer is removed when the given customer does not exist.")]
    public void Delete_WithCustomerViewModel_UnknownCustomer_ShouldNotRemoveCustomers()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel()]);

        //Act
        controller.Delete(new CustomerViewModel { Id = 2 });

        //Assert
        var customers = (IEnumerable<CustomerViewModel>)controller.List().Model;
        Assert.That(customers.Select(x => x.Id), Is.EqualTo(new long[] { 1 }));
    }

    [Test]
    [Description("Verifies that the response of a delete has the success message.")]
    public void Delete_WithCustomerViewModel_ExistingCustomer_ShouldReturnSuccess()
    {
        //Arrange
        using var controller = new CustomerController();
        controller.Create([new CustomerViewModel()]);

        //Act
        var result = controller.Delete(new CustomerViewModel { Id = 1 });

        //Assert
        Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":true,"message":"Customer deleted successfully!"}"""));
    }

    [Test]
    [Description("Verifies that the response is not found when the customer to delete does not exist.")]
    public void Delete_WithCustomerViewModel_UnknownCustomer_ShouldReturnNotFoundMessage()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.Delete(new CustomerViewModel { Id = 1 });

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Customer not found!"}"""));
        }
    }

    [Test]
    [Description("Verifies that the response is a bad request when the customer to delete is null.")]
    public void Delete_WithCustomerViewModel_NullRequest_ShouldReturnBadRequest()
    {
        //Arrange
        using var controller = new CustomerController();

        //Act
        var result = controller.Delete(null);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
            Assert.That(JsonSerializer.Serialize(result.Value), Is.EqualTo("""{"success":false,"message":"Invalid request data!"}"""));
        }
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerControllerTestCaseSource
{
    public static readonly object[] Details_UnknownId_ShouldReturnNotFound =
    [
        new object[] { -1 },
        new object[] { 0 },
        new object[] { 2 },
        new object[] { int.MaxValue }
    ];

    public static readonly object[] Create_WithCustomerViewModelArray_NullRequest_ShouldReturnBadRequest =
    [
        new object[] { null },
        new object[] { new CustomerViewModel[] { null } },
        new object[] { new CustomerViewModel[] { new(), null } }
    ];

    public static readonly object[] Edit_WithInt_UnknownId_ShouldReturnNotFound =
    [
        new object[] { -1 },
        new object[] { 0 },
        new object[] { 2 },
        new object[] { int.MaxValue }
    ];

    public static readonly object[] Delete_WithInt_UnknownId_ShouldReturnNotFound =
    [
        new object[] { -1 },
        new object[] { 0 },
        new object[] { 2 },
        new object[] { int.MaxValue }
    ];
}
