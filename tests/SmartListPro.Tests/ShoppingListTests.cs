using SmartListPro.Domain.Entities;
using SmartListPro.Domain.Interfaces;
using SmartListPro.Application.Services;
using SmartListPro.Application.DTOs;
using Moq;

namespace SmartListPro.Tests;

public class ShoppingListTests
{
    private readonly Mock<IShoppingListRepository> _mockListRepo;
    private readonly Mock<IGroceryItemRepository> _mockItemRepo;
    private readonly ShoppingListService _service;

    public ShoppingListTests()
    {
        _mockListRepo = new Mock<IShoppingListRepository>();
        _mockItemRepo = new Mock<IGroceryItemRepository>();
        _service = new ShoppingListService(_mockListRepo.Object, _mockItemRepo.Object);
    }

    [Fact]
    public async Task GetAllListsAsync_ReturnsListsWithItems()
    {
        // Arrange
        var lists = new List<ShoppingList>
        {
            new() { Id = 1, Name = "Weekly Groceries", Budget = 100 },
            new() { Id = 2, Name = "Party Supplies", Budget = 50 }
        };
        _mockListRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(lists);
        _mockItemRepo.Setup(r => r.GetByListIdAsync(1)).ReturnsAsync(new List<GroceryItem>
        {
            new() { Id = 1, Name = "Milk", Amount = 3.99m, Quantity = 2, ShoppingListId = 1 }
        });
        _mockItemRepo.Setup(r => r.GetByListIdAsync(2)).ReturnsAsync(new List<GroceryItem>());

        // Act
        var result = await _service.GetAllListsAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Weekly Groceries", result[0].Name);
        Assert.Single(result[0].Items);
    }

    [Fact]
    public async Task CreateListAsync_CreatesAndReturnsList()
    {
        // Arrange
        _mockListRepo.Setup(r => r.AddAsync(It.IsAny<ShoppingList>()))
            .ReturnsAsync((ShoppingList l) => { l.Id = 1; return l; });

        // Act
        var result = await _service.CreateListAsync("Test List", 50m);

        // Assert
        Assert.Equal("Test List", result.Name);
        Assert.Equal(50m, result.Budget);
        _mockListRepo.Verify(r => r.AddAsync(It.IsAny<ShoppingList>()), Times.Once);
    }

    [Fact]
    public async Task AddItemToListAsync_AddsItemToList()
    {
        // Arrange
        _mockItemRepo.Setup(r => r.AddAsync(It.IsAny<GroceryItem>()))
            .ReturnsAsync((GroceryItem i) => { i.Id = 1; return i; });

        var itemDto = new GroceryItemDto
        {
            Name = "Bread",
            Quantity = 1,
            Amount = 2.50m,
            ShoppingListId = 1
        };

        // Act
        var result = await _service.AddItemToListAsync(itemDto);

        // Assert
        Assert.Equal("Bread", result.Name);
        Assert.Equal(2.50m, result.Amount);
        _mockItemRepo.Verify(r => r.AddAsync(It.IsAny<GroceryItem>()), Times.Once);
    }

    [Fact]
    public void ShoppingList_TotalAmount_CalculatesCorrectly()
    {
        // Arrange
        var list = new ShoppingList
        {
            Budget = 100,
            Items = new List<GroceryItem>
            {
                new() { Name = "Milk", Amount = 3.99m, Quantity = 2 },
                new() { Name = "Bread", Amount = 2.50m, Quantity = 1 },
                new() { Name = "Eggs", Amount = 4.00m, Quantity = 1 }
            }
        };

        // Act
        var total = list.TotalAmount;
        var remaining = list.RemainingBudget;

        // Assert
        Assert.Equal(14.48m, total);
        Assert.Equal(85.52m, remaining);
    }

    [Fact]
    public void ShoppingList_PurchasedCount_CalculatesCorrectly()
    {
        // Arrange
        var list = new ShoppingList
        {
            Items = new List<GroceryItem>
            {
                new() { Name = "Milk", IsPurchased = true },
                new() { Name = "Bread", IsPurchased = false },
                new() { Name = "Eggs", IsPurchased = true }
            }
        };

        // Act
        var purchased = list.PurchasedCount;
        var total = list.TotalCount;

        // Assert
        Assert.Equal(2, purchased);
        Assert.Equal(3, total);
    }

    [Fact]
    public void GroceryItemDto_LineTotal_CalculatesCorrectly()
    {
        // Arrange
        var item = new GroceryItemDto
        {
            Name = "Milk",
            Amount = 3.99m,
            Quantity = 3
        };

        // Act
        var lineTotal = item.LineTotal;

        // Assert
        Assert.Equal(11.97m, lineTotal);
    }

    [Fact]
    public void FormatListForSharing_ReturnsFormattedString()
    {
        // Arrange
        var list = new ShoppingListDto
        {
            Name = "Weekly Groceries",
            Budget = 100,
            Items = new List<GroceryItemDto>
            {
                new() { Name = "Milk", Quantity = 2, Amount = 3.99m, IsPurchased = true },
                new() { Name = "Bread", Quantity = 1, Amount = 2.50m, IsPurchased = false, Remarks = "Whole wheat" }
            }
        };

        // Act
        var formatted = _service.FormatListForSharing(list);

        // Assert
        Assert.Contains("Weekly Groceries", formatted);
        Assert.Contains("Milk", formatted);
        Assert.Contains("Bread", formatted);
        Assert.Contains("Whole wheat", formatted);
        Assert.Contains("10.48", formatted);
    }
}
