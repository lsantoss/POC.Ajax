using POC.Ajax.Enums;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace POC.Ajax.Test.Unit.Enums;

[TestFixture]
[TestOf(typeof(Gender))]
[Category("Unit")]
internal class GenderTest
{
    [Test]
    [Description("Verifies that each gender keeps the number that the pages send to the controller.")]
    [TestCaseSource(typeof(GenderTestCaseSource), nameof(GenderTestCaseSource.Value_EachGender_ShouldKeepNumber))]
    public void Value_EachGender_ShouldKeepNumber(Gender gender, int expected)
    {
        //Act
        var value = (int)gender;

        //Assert
        Assert.That(value, Is.EqualTo(expected));
    }

    [Test]
    [Description("Verifies that each gender has the name displayed in the pages.")]
    [TestCaseSource(typeof(GenderTestCaseSource), nameof(GenderTestCaseSource.DisplayName_EachGender_ShouldReturnName))]
    public void DisplayName_EachGender_ShouldReturnName(Gender gender, string expected)
    {
        //Act
        var display = typeof(Gender).GetField(gender.ToString()).GetCustomAttribute<DisplayAttribute>();

        //Assert
        Assert.That(display.Name, Is.EqualTo(expected));
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class GenderTestCaseSource
{
    public static readonly object[] Value_EachGender_ShouldKeepNumber =
    [
        new object[] { Gender.Male, 0 },
        new object[] { Gender.Female, 1 },
        new object[] { Gender.Other, 2 }
    ];

    public static readonly object[] DisplayName_EachGender_ShouldReturnName =
    [
        new object[] { Gender.Male, "Male" },
        new object[] { Gender.Female, "Female" },
        new object[] { Gender.Other, "Other" }
    ];
}
