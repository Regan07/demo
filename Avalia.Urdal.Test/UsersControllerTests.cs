using Avalia.Urdal.API.Controllers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class UsersControllerTests
{
    [Fact]
    public async Task SendSmsToEquipmentCustomers_UsesWorkPhoneIfMobileIsEmpty()
    {
        // Arrange
        var smsServicesMock = new Mock<ISmsServices>();
        var defaultMailContentServicesMock = new Mock<IDefaultMailContentServices>();
        var userRepoMock = new Mock<IDBRepository<User>>();

        var users = new List<User>
        {
            new User
            {
                Id = 1,
                Mobile = "", // Mobile is empty
                WorkPhone = "12345678",
                WorkPhone_Dialcode = "+47"
            },
            new User
            {
                Id = 2,
                Mobile = "87654321",
                Phone_Dialcode = "+47"
            }
        };

        userRepoMock.Setup(r => r.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
            .ReturnsAsync((System.Linq.Expressions.Expression<System.Func<User, bool>> expr) =>
                users.Where(expr.Compile()).ToList());

        var controller = new UsersController(
            userRepoMock.Object,
            null, null, null, null, null, null, null, null, null, null
        );

        var model = new EquipmentCustomerSendSmsModel
        {
            ids = new List<int> { 1, 2 },
            Body = "Test SMS"
        };

        // Act
        var result = await controller.SendSmsToEquipmentCustomers(
            smsServicesMock.Object,
            defaultMailContentServicesMock.Object,
            model
        );

        // Assert
        smsServicesMock.Verify(s => s.SendMessage(It.Is<List<SmsSendModel>>(list =>
            list.Count == 2 &&
            list.Any(sms => sms.PhoneNumbers.Contains("+4712345678")) && // WorkPhone used for user 1
            list.Any(sms => sms.PhoneNumbers.Contains("+4787654321"))    // Mobile used for user 2
        )), Times.Once);

        Assert.IsType<ActionResult<bool>>(result);
    }
}
