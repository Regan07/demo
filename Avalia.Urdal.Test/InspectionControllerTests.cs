using Avalia.Urdal.API.Controllers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DTO;
using Avalia.Urdal.BLL.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Avalia.Urdal.API.Tests.Controllers
{
    public class InspectionControllerTests
    {
        private readonly Mock<IInspectionServices> _inspectionServicesMock;
        private readonly InspectionController _controller;

        public InspectionControllerTests()
        {
            _inspectionServicesMock = new Mock<IInspectionServices>();
            _controller = new InspectionController(
                null, null, null, null, null, null, null, null, null, _inspectionServicesMock.Object, null
            );
        }

        [Fact]
        public async Task Report_ReturnsInspectionReportResults()
        {
            // Arrange
            var filter = new InspectionReportFilter();
            var expectedResults = new List<InspectionReportResult>
            {
                new InspectionReportResult { InspectedByName = "John", CustomerName = "Acme" }
            };
            _inspectionServicesMock.Setup(s => s.GetInspectionReport(filter))
                .ReturnsAsync(expectedResults);

            // Act
            var result = await _controller.Report(filter);

            // Assert
            Assert.Equal(expectedResults, result);
        }

        [Fact]
        public async Task GetWithLastInspectionReportAsExcel_ReturnsFileName()
        {
            // Arrange
            var filter = new InspectionReportFilter();
            var reportResults = new List<InspectionReportResult>
            {
                new InspectionReportResult { InspectedByName = "Jane", CustomerName = "Beta" }
            };
            var filePath = @"C:\temp\report.xlsx";
            _inspectionServicesMock.Setup(s => s.GetInspectionReport(filter))
                .ReturnsAsync(reportResults);
            _inspectionServicesMock.Setup(s => s.GetInspectionReportsAsXlsx(reportResults))
                .ReturnsAsync(filePath);

            // Act
            var result = await _controller.GetWithLastInspectionReportAsExcel(filter);

            // Assert
            Assert.Equal("report.xlsx", result);
        }
    }
}
