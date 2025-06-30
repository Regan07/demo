using Avalia.Urdal.API.Controllers;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

public class ProductFavoritesControllerTests
{
    [Fact]
    public async Task GetByUser_ReturnsFavoritesForUser()
    {
        // Arrange
        var userId = 5;
        var favorites = new List<ProductFavorite>
        {
            new ProductFavorite { Id = 1, UserId = userId, ProductId = 10 },
            new ProductFavorite { Id = 2, UserId = userId, ProductId = 20 }
        };

        var repoMock = new Mock<IDBRepository<ProductFavorite>>();
        repoMock.Setup(r => r.GetMultiple(It.IsAny<System.Linq.Expressions.Expression<System.Func<ProductFavorite, bool>>>()))
            .ReturnsAsync(favorites);

        var controller = new ProductFavoritesController(repoMock.Object);

        // Act
        var result = await controller.GetByUser(userId);

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, f => Assert.Equal(userId, f.UserId));
    }

    [Fact]
    public async Task Post_AddsFavorite_WhenNotExists()
    {
        // Arrange
        var model = new ProductFavorite { UserId = 1, ProductId = 2 };
        var repoMock = new Mock<IDBRepository<ProductFavorite>>();
        repoMock.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<ProductFavorite, bool>>>()))
            .ReturnsAsync((ProductFavorite)null);
        repoMock.Setup(r => r.Add(model, false)).ReturnsAsync(model);

        var controller = new ProductFavoritesController(repoMock.Object);

        // Act
        var result = await controller.Post(model);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ProductFavorite>>(result);
        var value = Assert.IsType<ProductFavorite>(actionResult.Value);
        Assert.Equal(model.UserId, value.UserId);
        Assert.Equal(model.ProductId, value.ProductId);
    }

    [Fact]
    public async Task Post_RemovesFavorite_WhenExists()
    {
        // Arrange
        var existing = new ProductFavorite { Id = 7, UserId = 1, ProductId = 2 };
        var model = new ProductFavorite { UserId = 1, ProductId = 2 };
        var repoMock = new Mock<IDBRepository<ProductFavorite>>();
        repoMock.Setup(r => r.GetSingle(It.IsAny<System.Linq.Expressions.Expression<System.Func<ProductFavorite, bool>>>()))
            .ReturnsAsync(existing);
        repoMock.Setup(r => r.Delete(It.Is<ProductFavorite>(f => f.Id == existing.Id), false)).ReturnsAsync(true);

        var controller = new ProductFavoritesController(repoMock.Object);

        // Act
        var result = await controller.Post(model);

        // Assert
        var actionResult = Assert.IsType<ActionResult<ProductFavorite>>(result);
        var value = Assert.IsType<ProductFavorite>(actionResult.Value);
        Assert.Equal(0, value.Id);
        Assert.Equal(model.UserId, value.UserId);
        Assert.Equal(model.ProductId, value.ProductId);
    }
}
