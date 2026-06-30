using aspnet_core_unit_1.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace aspnet_core_unit_1.UnitTests;

public class HomeTests
{
    [Fact]
    public void TestCheckCountValue_WhenIsAboveTwenty_ThrowsException()
    {
        // ARRANGE
        var controller = new HomeController();
        int i = 500;

        // ACT
        Action result = () => controller.CheckCountValue(i);

        // ASSERT
        Assert.Throws<Exception>(result);
    }

    [Fact]
    public void TestCheckCountValue_WhenIsLessThanTwenty_ReturnsView()
    {
        // ARRANGE
        var controller = new HomeController();
        int i = 2;

        // ACT
        var result = controller.CheckCountValue(i);

        // ASSERT
        Assert.IsType<ViewResult>(result);
    }
}
