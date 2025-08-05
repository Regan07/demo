using Avalia.Urdal.API.Controllers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Moq.AutoMock;
using System;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Microsoft.AspNetCore.Routing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using System.Linq.Expressions;
using System.Reflection;


namespace Avalia.Urdal.Test
{
    public class CertificateTest
    {
        private readonly AutoMocker _mocker;
        private readonly CertificatesController _controller;

        public CertificateTest()
        {
            _mocker = new AutoMocker();

            _mocker.GetMock<IAuthServices>().Setup(auth => auth.GetDomain()).Returns("urdal");

            _controller = _mocker.CreateInstance<CertificatesController>();
        }   

        //[Fact]
        //public async Task GetOrderDataOnCertificate_PrivateMethod_WorksAsExpected()
        //{
        //    var orderId = 123;
        //    var model = new CertificateViewModel();

        //    var orderObj = new Order { Id = orderId, Number = 12300, CustomerId = 10 };
        //    var customerObj = new Customer { Id = 10, Name = "Test Customer", Language = "EN" };

        //    _mocker.GetMock<IDBRepository<Order>>()
        //        .Setup(repo => repo.GetSingle(It.IsAny<Expression<Func<Order, bool>>>()))
        //        .ReturnsAsync(orderObj);

        //    _mocker.GetMock<IDBRepository<Customer>>()
        //        .Setup(repo => repo.GetSingle(It.IsAny<Expression<Func<Customer, bool>>>()))
        //        .ReturnsAsync(customerObj);

        //    // Use reflection to get the private method
        //    var methodInfo = typeof(CertificatesController)
        //        .GetMethod("getOrderDataOnCertificate", BindingFlags.NonPublic | BindingFlags.Instance);

        //    Assert.NotNull(methodInfo);

        //    // Invoke and await the private async method
        //    var task = (Task<CertificateViewModel>)methodInfo.Invoke(_controller, new object[] { orderId, model });
        //    var result = await task;

        //    // Assert the expected result
        //    Assert.NotNull(result);
        //    Assert.Equal("12300", result.OrderNumber);
        //    Assert.Equal("Test Customer", result.CustomerName);
        //    Assert.Equal("EN", result.CustomerLang);
        //}
    }
}
