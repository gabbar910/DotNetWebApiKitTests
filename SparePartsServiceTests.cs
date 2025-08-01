using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using DotNetApiStarterKit.Models;
using DotNetApiStarterKit.Services;
using System.Text.Json;

namespace DotNetWebAPIKit.Tests.Services;

public class SparePartsServiceTests : IAsyncLifetime
{
    private readonly string _testDataPath;
    private readonly string _testPartsFilePath;
    private readonly Mock<IWebHostEnvironment> _mockEnvironment;
    private readonly Mock<ILogger<SparePartsService>> _mockLogger;
    private readonly SparePartsService _partsService;

    public SparePartsServiceTests()
    {
        _testDataPath = Path.Combine(Directory.GetCurrentDirectory(), "SparePartsServiceTests");
        _testPartsFilePath = Path.Combine(_testDataPath, "data", "spareparts_inventory.json");

        _mockEnvironment = new Mock<IWebHostEnvironment>();
        _mockEnvironment.Setup(env => env.ContentRootPath).Returns(_testDataPath);

        _mockLogger = new Mock<ILogger<SparePartsService>>();

        _partsService = new SparePartsService(_mockEnvironment.Object, _mockLogger.Object);
    }

    public async Task InitializeAsync()
    {
        // Create test data directory
        Directory.CreateDirectory(Path.GetDirectoryName(_testPartsFilePath)!);

        // Create test data file with sample customers
        var testParts = new List<SparePart>
        {
            new SparePart
            {
                PartId = 1,
                PartName = "Brake Pad",
                Price = 29.99m,
                StockQuantity = 100
            },
            new SparePart
            {
                PartId = 2,
                PartName = "Oil Filter",
                Price = 15.49m,
                StockQuantity = 200
            }
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = true
        };

        var jsonContent = JsonSerializer.Serialize(testParts, options);
        await File.WriteAllTextAsync(_testPartsFilePath, jsonContent);
    }

    public async Task DisposeAsync()
    {
        // Clean up test data directory
        if (Directory.Exists(_testDataPath))
        {
            Directory.Delete(_testDataPath, true);
        }
        await Task.CompletedTask;
    }

    [Fact]
    public async Task GetAllSparePartsAsync_ShouldReturnListOSpareParts()
    {
        // Act
        var parts = await _partsService.GetAllSparePartsAsync();

        // Assert
        Assert.NotNull(parts);
        Assert.IsAssignableFrom<IEnumerable<SparePart>>(parts);
        var partsList = parts.ToList();
        Assert.Equal(2, partsList.Count);
        Assert.Contains(partsList, p => p.PartName == "Brake Pad");
        Assert.Contains(partsList, p => p.PartName == "Oil Filter");
    }

    [Fact]
    public async Task GetAllSparePartsAsync_WhenFileDoesNotExist_ShouldReturnEmptyList()
    {
        // Arrange
        File.Delete(_testPartsFilePath);

        // Act
        var parts = await _partsService.GetAllSparePartsAsync();

        // Assert
        Assert.NotNull(parts);
        Assert.Empty(parts);
    }

    [Fact]
    public async Task GetSparePartByIdAsync_WithValidId_ShouldReturnSparePart()
    {
        // Act
        var part = await _partsService.GetSparePartByIdAsync(1);

        // Assert
        Assert.NotNull(part);
        Assert.Equal(1, part.PartId);
        Assert.Equal("Brake Pad", part.PartName);
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var part = await _partsService.GetSparePartByIdAsync(9999999);

        // Assert
        Assert.Null(part);
    }

    [Fact]
    public async Task CreateSparePartAsync_ShouldAddNewSparePartWithGeneratedId()
    {
        // Arrange
        var newPart = new SparePart
        {
            PartName = "Defroster gell",
            Price = 125,
            StockQuantity = 500,
            Category = "Accessories",
            Manufacturer = "CoolTech",
            CompatibleMake = "Generic",
            CompatibleModel = "Universal",
            Location = "Warehouse A"    
        };

        // Act
        var createdPart = await _partsService.CreateSparePartAsync(newPart);

        // Assert
        Assert.NotNull(createdPart);
        Assert.Equal(3, createdPart.PartId); // Should be max existing ID + 1
        Assert.Equal("Defroster gell", createdPart.PartName);
        Assert.Equal("Accessories", createdPart.Category);
        Assert.Equal("CoolTech", createdPart.Manufacturer);
        Assert.Equal("Generic", createdPart.CompatibleMake);
        Assert.Equal("Universal", createdPart.CompatibleModel);
        Assert.Equal("Warehouse A", createdPart.Location);
        Assert.Equal(125, createdPart.Price);
        Assert.Equal(500, createdPart.StockQuantity); 

        // Verify customer was actually saved
        var allParts= await _partsService.GetAllSparePartsAsync();
        Assert.Equal(3, allParts.Count());
        Assert.Contains(allParts, p => p.PartId == 3 && p.PartName == "Defroster gell");
    }
}