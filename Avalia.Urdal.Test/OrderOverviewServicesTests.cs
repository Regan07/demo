using System.Collections.Generic;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.API.Services;
using Xunit;

namespace Avalia.Urdal.Test
{
    public class OrderOverviewServicesTests
    {
        [Fact]
        public void makeSureStockAdjustedFlagIsSet_ReturnsTrue_WhenPackedQtyEqualsToInvoice()
        {
            // Arrange
            var service = TestHelper.CreateOrderOverviewServices();
            var item = new OrderOverview
            {
                Id = 1,
                IsPacked = true,
                IsPackedAndStockAdjusted = null,
                To_Invoice = 5
            };
            var packedItems = new List<PackingListItem>
            {
                new PackingListItem { OrderOverviewId = 1, PackedQty = 2 },
                new PackingListItem { OrderOverviewId = 1, PackedQty = 3 }
            };

            // Act
            var result = service.InvokeMakeSureStockAdjustedFlagIsSet(item, packedItems);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void makeSureStockAdjustedFlagIsSet_ReturnsTrue_WhenIsPackedAndStockIsFalse()
        {
            // Arrange
            var service = TestHelper.CreateOrderOverviewServices();
            var item = new OrderOverview
            {
                Id = 1,
                IsPacked = true,
                IsPackedAndStockAdjusted = false,
                To_Invoice = 5
            };
            var packedItems = new List<PackingListItem>
            {
                new PackingListItem { OrderOverviewId = 1, PackedQty = 5 }
            };

            // Act
            var result = service.InvokeMakeSureStockAdjustedFlagIsSet(item, packedItems);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void makeSureStockAdjustedFlagIsSet_ReturnsTrue_WhenIsPackedIsTrue()
        {
            // Arrange
            var service = TestHelper.CreateOrderOverviewServices();
            var item = new OrderOverview
            {
                Id = 1,
                IsPacked = true,
                IsPackedAndStockAdjusted = true,
                To_Invoice = 5
            };
            var packedItems = new List<PackingListItem>
            {
                new PackingListItem { OrderOverviewId = 1, PackedQty = 5 }
            };

            // Act
            var result = service.InvokeMakeSureStockAdjustedFlagIsSet(item, packedItems);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void makeSureStockAdjustedFlagIsSet_ReturnsNull_WhenPackedQtyNotEqualsToInvoice()
        {
            // Arrange
            var service = TestHelper.CreateOrderOverviewServices();
            var item = new OrderOverview
            {
                Id = 1,
                IsPacked = true,
                IsPackedAndStockAdjusted = null,
                To_Invoice = 10
            };
            var packedItems = new List<PackingListItem>
            {
                new PackingListItem { OrderOverviewId = 1, PackedQty = 3 }
            };

            // Act
            var result = service.InvokeMakeSureStockAdjustedFlagIsSet(item, packedItems);

            // Assert
            Assert.True(result == null || result == false);
        }

        [Fact]
        public void makeSureStockAdjustedFlagIsSet_ReturnsExistingValue_WhenAlreadyTrue()
        {
            // Arrange
            var service = TestHelper.CreateOrderOverviewServices();
            var item = new OrderOverview
            {
                Id = 1,
                IsPacked = true,
                IsPackedAndStockAdjusted = true,
                To_Invoice = 5
            };
            var packedItems = new List<PackingListItem>
            {
                new PackingListItem { OrderOverviewId = 1, PackedQty = 5 }
            };

            // Act
            var result = service.InvokeMakeSureStockAdjustedFlagIsSet(item, packedItems);

            // Assert
            Assert.True(result);
        }
    }

    // Helper to access private method
    public static class TestHelper
    {
        public static OrderOverviewServices CreateOrderOverviewServices()
        {
            // Use Moq or minimal constructor as needed for your test setup
            return (OrderOverviewServices)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(OrderOverviewServices));
        }

        public static bool? InvokeMakeSureStockAdjustedFlagIsSet(this OrderOverviewServices service, OrderOverview item, List<PackingListItem> packedItems)
        {
            var method = typeof(OrderOverviewServices).GetMethod("makeSureStockAdjustedFlagIsSet", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (bool?)method.Invoke(service, new object[] { item, packedItems });
        }
    }
}