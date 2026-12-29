using POC.Ajax.Enums;
using POC.Ajax.Models.Customer;
using System.ComponentModel.DataAnnotations;

namespace POC.Ajax.Test.Unit.Models.Customer;

[TestFixture]
[TestOf(typeof(CustomerViewModel))]
[Category("Unit")]
internal class CustomerViewModelTest
{
    [Test]
    [Description("Verifies that a new customer has the default values.")]
    public void Constructor_WithoutParameters_ShouldSetDefaultValues()
    {
        //Act
        var customer = new CustomerViewModel();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(customer.Id, Is.Zero);
            Assert.That(customer.Name, Is.Null);
            Assert.That(customer.Birth, Is.Null);
            Assert.That(customer.Gender, Is.Null);
        }
    }

    [Test]
    [Description("Verifies that a customer with all the fields is valid.")]
    [TestCaseSource(typeof(CustomerViewModelTestCaseSource), nameof(CustomerViewModelTestCaseSource.Validate_FilledFields_ShouldBeValid))]
    public void Validate_FilledFields_ShouldBeValid(CustomerViewModel customer)
    {
        //Act
        var invalidFields = GetInvalidFields(customer);

        //Assert
        Assert.That(invalidFields, Is.Empty);
    }

    [Test]
    [Description("Verifies that a customer with a missing or unknown value is not valid.")]
    [TestCaseSource(typeof(CustomerViewModelTestCaseSource), nameof(CustomerViewModelTestCaseSource.Validate_InvalidField_ShouldReturnField))]
    public void Validate_InvalidField_ShouldReturnField(CustomerViewModel customer, string expectedField)
    {
        //Act
        var invalidFields = GetInvalidFields(customer);

        //Assert
        Assert.That(invalidFields, Is.EqualTo([expectedField]));
    }

    private static string[] GetInvalidFields(CustomerViewModel customer)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(customer, new ValidationContext(customer), results, validateAllProperties: true);
        return [.. results.SelectMany(x => x.MemberNames)];
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerViewModelTestCaseSource
{
    private static readonly DateTime birth = new(1990, 5, 20);

    public static readonly object[] Validate_FilledFields_ShouldBeValid =
    [
        new object[] { new CustomerViewModel { Name = "Ana", Birth = birth, Gender = Gender.Male } },
        new object[] { new CustomerViewModel { Name = "Ana", Birth = birth, Gender = Gender.Female } },
        new object[] { new CustomerViewModel { Name = "Ana", Birth = birth, Gender = Gender.Other } }
    ];

    public static readonly object[] Validate_InvalidField_ShouldReturnField =
    [
        new object[] { new CustomerViewModel { Name = null, Birth = birth, Gender = Gender.Male }, "Name" },
        new object[] { new CustomerViewModel { Name = string.Empty, Birth = birth, Gender = Gender.Male }, "Name" },
        new object[] { new CustomerViewModel { Name = " ", Birth = birth, Gender = Gender.Male }, "Name" },
        new object[] { new CustomerViewModel { Name = "Ana", Birth = null, Gender = Gender.Male }, "Birth" },
        new object[] { new CustomerViewModel { Name = "Ana", Birth = birth, Gender = null }, "Gender" },
        new object[] { new CustomerViewModel { Name = "Ana", Birth = birth, Gender = (Gender)99 }, "Gender" }
    ];
}
