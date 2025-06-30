using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Controllers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

public class InternalEquipmentsControllerTests
{
    [Fact]
    public async Task PaginateAndFilter_ReturnsPaginationResponse()
    {
        // Arrange
        var dBRepositoryMock = new Mock<IDBRepository<InternalEquipment>>();
        var dBProcedureRepositoryMock = new Mock<IDBProcedureRepository>();
        var commonSettingsRepositoryMock = new Mock<IDBRepository<CommonSetting>>();
        var approvalHistoryRepositoryMock = new Mock<IDBRepository<InternalEquipmentApprovalHistory>>();
        var userDBRepositoryMock = new Mock<IDBRepository<User>>();
        var translationRepositoryMock = new Mock<IDBRepository<Translation>>();
        var authServicesMock = new Mock<IAuthServices>();
        var internalEquipmentChecklistMock = new Mock<IDBRepository<InternalEquipmentChecklist>>();
        var internalEquipmentUsageHistoryMock = new Mock<IDBRepository<InternalEquipmentUsageHistory>>();
        var systemCertificateRepositoryMock = new Mock<IDBRepository<SystemCertificate>>();

        var paginationRequest = new InternalEquipmentPaginationRequest
        {
            page = 1,
            rowsPerPage = 10,
            Type_Ids = new List<int>() // Ensure Type_Ids is set to avoid empty typeIds parameter
        };

        var expectedItems = new List<InternalEquipmentViewModel>
        {
            new InternalEquipmentViewModel { Id = 1, InternalEquipmentChecklistCount = 2, Total = 2 },
            new InternalEquipmentViewModel { Id = 2, InternalEquipmentChecklistCount = 3, Total = 2 }
        };

        dBProcedureRepositoryMock
            .Setup(r => r.PaginateInternalEquipments(It.IsAny<Dapper.DynamicParameters>()))
            .ReturnsAsync(expectedItems);

        internalEquipmentUsageHistoryMock
            .Setup(r => r.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<InternalEquipmentUsageHistory, bool>>>()))
            .ReturnsAsync(new List<InternalEquipmentUsageHistory>());

        var controller = new InternalEquipmentsController(
            dBRepositoryMock.Object,
            dBProcedureRepositoryMock.Object,
            commonSettingsRepositoryMock.Object,
            approvalHistoryRepositoryMock.Object,
            userDBRepositoryMock.Object,
            translationRepositoryMock.Object,
            authServicesMock.Object,
            internalEquipmentChecklistMock.Object,
            internalEquipmentUsageHistoryMock.Object,
            systemCertificateRepositoryMock.Object
        );

        // Act
        var result = await controller.PaginateAndFilter(paginationRequest);

        // Assert
        var okResult = Assert.IsType<ActionResult<PaginationResponse<InternalEquipmentViewModel>>>(result);
        var response = Assert.IsType<PaginationResponse<InternalEquipmentViewModel>>(okResult.Value);
        Assert.Equal(2, response.total);
        Assert.Contains(response.items, x => x.Id == 1 && x.InternalEquipmentChecklistCount == 2);
        Assert.Contains(response.items, x => x.Id == 2 && x.InternalEquipmentChecklistCount == 3);
    }
}
