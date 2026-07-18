using System.Linq.Expressions;
using AutoMapper;
using CleanArchitecture.Application;
using CleanArchitecture.Application.Services;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Shared.Models;
using CleanArchitecture.Shared.Models.Product;
using Moq;

namespace CleanArchitecture.Unittest.TestCase;

public class ProductServiceTest
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IMapper> _mapperMock = new();

    private ProductService _productService;

    [Fact]
    public async Task ProductService_GetById_ShouldReturnAProduct()
    {
        // Arrange
        int productId = 1;

        var expectedEntity = new Product
        {
            Id = productId,
            Name = "iPhone 15",
            Price = 1200,
            Colour = "Black"
        };

        var expectedDto = new ProductDTO
        {
            Id = productId,
            Name = "iPhone 15",
            Price = 1200,
            Colour = "Black"
        };

        _unitOfWorkMock.Setup(x =>
            x.ProductRepository.FirstOrDefaultAsync(
                p => p.Id == productId,
                null))
            .ReturnsAsync(expectedEntity);

        _mapperMock
            .Setup(x => x.Map<ProductDTO>(expectedEntity))
            .Returns(expectedDto);

        _productService = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object);

        // Act
        var actual = await _productService.Get(productId);

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(expectedDto.Id, actual.Id);
        Assert.Equal(expectedDto.Name, actual.Name);
        Assert.Equal(expectedDto.Price, actual.Price);
        Assert.Equal(expectedDto.Colour, actual.Colour);
    }

    [Fact]
    public async Task ProductService_Get_ShouldReturnProducts()
    {
        // Arrange

        var products = new List<ProductDTO>
        {
            new()
            {
                Id = 1,
                Name = "iPhone",
                Price = 1200,
                Colour = "Black"
            },
            new()
            {
                Id = 2,
                Name = "Samsung",
                Price = 1000,
                Colour = "Blue"
            }
        };

        var expectedResult = new Pagination<ProductDTO>(
            products,
            products.Count,
            0,
            2);

        _unitOfWorkMock.Setup(x =>
            x.ProductRepository.ToPagination(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Func<IQueryable<Product>, IQueryable<Product>>>(),
                It.IsAny<Expression<Func<Product, object>>>(),
                It.IsAny<bool>(),
                It.IsAny<Expression<Func<Product, ProductDTO>>>()))
            .ReturnsAsync(expectedResult);

        _productService = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object);

        // Act

        var actual = await _productService.Get(0, 2);

        // Assert

        Assert.NotNull(actual);
        Assert.Equal(expectedResult.TotalCount, actual.TotalCount);
        Assert.Equal(expectedResult.PageSize, actual.PageSize);
        Assert.Equal(expectedResult.CurrentPage, actual.CurrentPage);
        Assert.Equal(expectedResult.TotalPages, actual.TotalPages);
        Assert.Equal(expectedResult.HasNext, actual.HasNext);
        Assert.Equal(expectedResult.HasPrevious, actual.HasPrevious);

        Assert.Equal(
            expectedResult.Items.Count(),
            actual.Items.Count());

        var expected = expectedResult.Items.ToList();
        var result = actual.Items.ToList();

        for (int i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i].Id, result[i].Id);
            Assert.Equal(expected[i].Name, result[i].Name);
            Assert.Equal(expected[i].Price, result[i].Price);
            Assert.Equal(expected[i].Colour, result[i].Colour);
        }
    }

    [Fact]
    public async Task ProductService_Add_ShouldAddProduct()
    {
        // Arrange

        var entity = new Product
        {
            Id = 1,
            Name = "MacBook Pro",
            Price = 2500,
            Colour = "Silver"
        };

        _mapperMock.Setup(x => x.Map<ProductDTO>(entity))
            .Returns(new ProductDTO
            {
                Id = 1,
                Name = "MacBook Pro",
                Price = 2500,
                Colour = "Silver"
            });

        _unitOfWorkMock
            .Setup(x => x.ProductRepository.AddAsync(It.IsAny<Product>()))
            .Returns(Task.CompletedTask);

        _productService = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object);

        // Act

        await _productService.Add(new AddProductRequest
        {
            Name = "MacBook Pro",
            Price = 2500,
            Colour = "Silver"
        }, CancellationToken.None);

        // Assert

        _unitOfWorkMock.Verify(
            x => x.ExecuteTransactionAsync(
                It.IsAny<Func<Task>>(),
                CancellationToken.None),
            Times.Once);
    }

    [Fact]
    public async Task ProductService_Update_ShouldUpdateProduct()
    {
        // Arrange

        var request = new UpdateProductRequest
        {
            Id = 1,
            Name = "MacBook Air",
            Price = 1800,
            Colour = "Space Gray"
        };

        _unitOfWorkMock.Setup(x =>
            x.ProductRepository.AnyAsync(
                It.IsAny<Expression<Func<Product, bool>>>()))
            .ReturnsAsync(false);

        _productService = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object);

        // Act

        await _productService.Update(
            request,
            CancellationToken.None);

        // Assert

        _unitOfWorkMock.Verify(x =>
            x.ProductRepository.AnyAsync(
                It.IsAny<Expression<Func<Product, bool>>>()),
            Times.Once);
    }

    [Fact]
    public async Task ProductService_Delete_ShouldRemoveProduct()
    {
        // Arrange

        int productId = 1;

        var entity = new Product
        {
            Id = productId,
            Name = "Dell Laptop",
            Price = 1500,
            Colour = "Black"
        };

        _unitOfWorkMock.Setup(x =>
            x.ProductRepository.FirstOrDefaultAsync(
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Func<IQueryable<Product>, IQueryable<Product>>>()))
            .ReturnsAsync(entity);

        _productService = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object);

        // Act

        await _productService.Delete(
            productId,
            CancellationToken.None);

        // Assert

        _unitOfWorkMock.Verify(x =>
            x.ProductRepository.FirstOrDefaultAsync(
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Func<IQueryable<Product>, IQueryable<Product>>>()),
            Times.Once);
    }
    [Fact]
    public async Task ProductService_Get_WithColour_ShouldReturnFilteredProducts()
    {
        // Arrange
        string colour = "Black";

        var products = new List<ProductDTO>
    {
        new ProductDTO
        {
            Id = 1,
            Name = "iPhone 15",
            Price = 1200,
            Colour = "Black"
        },
        new ProductDTO
        {
            Id = 2,
            Name = "Dell XPS",
            Price = 1800,
            Colour = "Black"
        }
    };

        var expectedResult = new Pagination<ProductDTO>(
            products,
            products.Count,
            0,
            10);

        _unitOfWorkMock.Setup(x =>
            x.ProductRepository.ToPagination(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Func<IQueryable<Product>, IQueryable<Product>>>(),
                It.IsAny<Expression<Func<Product, object>>>(),
                It.IsAny<bool>(),
                It.IsAny<Expression<Func<Product, ProductDTO>>>()))
            .ReturnsAsync(expectedResult);

        _productService = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object);

        // Act
        var actual = await _productService.Get(0, 10, colour);

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(2, actual.Items.Count());

        Assert.All(actual.Items, p =>
            Assert.Equal("Black", p.Colour));

        _unitOfWorkMock.Verify(x =>
            x.ProductRepository.ToPagination(
                0,
                10,
                It.IsAny<Expression<Func<Product, bool>>>(),
                It.IsAny<Func<IQueryable<Product>, IQueryable<Product>>>(),
                It.IsAny<Expression<Func<Product, object>>>(),
                true,
                It.IsAny<Expression<Func<Product, ProductDTO>>>()),
            Times.Once);
    }
}
