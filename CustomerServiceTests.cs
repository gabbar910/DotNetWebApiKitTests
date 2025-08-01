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

public class CustomerServiceTests : IAsyncLifetime
{
    private readonly string _testDataPath;
    private readonly string _testCustomerFilePath;
    private readonly Mock<IWebHostEnvironment> _mockEnvironment;
    private readonly Mock<ILogger<CustomerService>> _mockLogger;
    private readonly CustomerService _customerService;

    public CustomerServiceTests()
    {
        _testDataPath = Path.Combine(Path.GetTempPath(), "CustomerServiceTests");
        _testCustomerFilePath = Path.Combine(_testDataPath, "data", "customer.json");
        
        _mockEnvironment = new Mock<IWebHostEnvironment>();
        _mockEnvironment.Setup(env => env.ContentRootPath).Returns(_testDataPath);
        
        _mockLogger = new Mock<ILogger<CustomerService>>();
        _customerService = new CustomerService(_mockEnvironment.Object, _mockLogger.Object);
    }

    public async Task InitializeAsync()
    {
        // Create test data directory
        Directory.CreateDirectory(Path.GetDirectoryName(_testCustomerFilePath)!);
        
        // Create test data file with sample customers
        var testCustomers = new List<Customer>
        {
            new Customer
            {
                CustomerId = 1,
                Name = "John Doe",
                Address = "123 Main St",
                Pincode = "12345",
                State = "CA",
                City = "Los Angeles"
            },
            new Customer
            {
                CustomerId = 2,
                Name = "Jane Smith",
                Address = "456 Oak Ave",
                Pincode = "67890",
                State = "NY",
                City = "New York"
            }
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = true
        };

        var jsonContent = JsonSerializer.Serialize(testCustomers, options);
        await File.WriteAllTextAsync(_testCustomerFilePath, jsonContent);
    }

    public async Task DisposeAsync()
    {
        // Clean up test data
        if (Directory.Exists(_testDataPath))
        {
            Directory.Delete(_testDataPath, true);
        }
        await Task.CompletedTask;
    }

    [Fact]
    public async Task GetAllCustomersAsync_ShouldReturnListOfCustomers()
    {
        // Act
        var customers = await _customerService.GetAllCustomersAsync();

        // Assert
        Assert.NotNull(customers);
        Assert.IsAssignableFrom<IEnumerable<Customer>>(customers);
        var customerList = customers.ToList();
        Assert.Equal(2, customerList.Count);
        Assert.Contains(customerList, c => c.Name == "John Doe");
        Assert.Contains(customerList, c => c.Name == "Jane Smith");
    }

    [Fact]
    public async Task GetAllCustomersAsync_WhenFileDoesNotExist_ShouldReturnEmptyList()
    {
        // Arrange
        File.Delete(_testCustomerFilePath);

        // Act
        var customers = await _customerService.GetAllCustomersAsync();

        // Assert
        Assert.NotNull(customers);
        Assert.Empty(customers);
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WithValidId_ShouldReturnCustomer()
    {
        // Act
        var customer = await _customerService.GetCustomerByIdAsync(1);

        // Assert
        Assert.NotNull(customer);
        Assert.Equal(1, customer.CustomerId);
        Assert.Equal("John Doe", customer.Name);
        Assert.Equal("123 Main St", customer.Address);
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Act
        var customer = await _customerService.GetCustomerByIdAsync(999);

        // Assert
        Assert.Null(customer);
    }

    [Fact]
    public async Task CreateCustomerAsync_ShouldAddNewCustomerWithGeneratedId()
    {
        // Arrange
        var newCustomer = new Customer
        {
            Name = "Bob Johnson",
            Address = "789 Pine St",
            Pincode = "54321",
            State = "TX",
            City = "Houston"
        };

        // Act
        var createdCustomer = await _customerService.CreateCustomerAsync(newCustomer);

        // Assert
        Assert.NotNull(createdCustomer);
        Assert.Equal(3, createdCustomer.CustomerId); // Should be max existing ID + 1
        Assert.Equal("Bob Johnson", createdCustomer.Name);
        Assert.Equal("789 Pine St", createdCustomer.Address);

        // Verify customer was actually saved
        var allCustomers = await _customerService.GetAllCustomersAsync();
        Assert.Equal(3, allCustomers.Count());
        Assert.Contains(allCustomers, c => c.CustomerId == 3 && c.Name == "Bob Johnson");
    }

    [Fact]
    public async Task CreateCustomerAsync_WhenNoExistingCustomers_ShouldAssignId1()
    {
        // Arrange
        File.Delete(_testCustomerFilePath);
        var newCustomer = new Customer
        {
            Name = "First Customer",
            Address = "100 First St",
            Pincode = "00001",
            State = "FL",
            City = "Miami"
        };

        // Act
        var createdCustomer = await _customerService.CreateCustomerAsync(newCustomer);

        // Assert
        Assert.NotNull(createdCustomer);
        Assert.Equal(1, createdCustomer.CustomerId);
        Assert.Equal("First Customer", createdCustomer.Name);
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithValidId_ShouldUpdateCustomer()
    {
        // Arrange
        var updatedCustomer = new Customer
        {
            Name = "John Doe Updated",
            Address = "123 Updated St",
            Pincode = "99999",
            State = "CA",
            City = "San Francisco"
        };

        // Act
        var result = await _customerService.UpdateCustomerAsync(1, updatedCustomer);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.CustomerId);
        Assert.Equal("John Doe Updated", result.Name);
        Assert.Equal("123 Updated St", result.Address);
        Assert.Equal("99999", result.Pincode);
        Assert.Equal("San Francisco", result.City);

        // Verify the update was persisted
        var retrievedCustomer = await _customerService.GetCustomerByIdAsync(1);
        Assert.NotNull(retrievedCustomer);
        Assert.Equal("John Doe Updated", retrievedCustomer.Name);
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        var updatedCustomer = new Customer
        {
            Name = "Non-existent Customer",
            Address = "999 Nowhere St",
            Pincode = "00000",
            State = "XX",
            City = "Nowhere"
        };

        // Act
        var result = await _customerService.UpdateCustomerAsync(999, updatedCustomer);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteCustomerAsync_WithValidId_ShouldDeleteCustomerAndReturnTrue()
    {
        // Act
        var result = await _customerService.DeleteCustomerAsync(1);

        // Assert
        Assert.True(result);

        // Verify customer was deleted
        var deletedCustomer = await _customerService.GetCustomerByIdAsync(1);
        Assert.Null(deletedCustomer);

        // Verify other customers still exist
        var remainingCustomers = await _customerService.GetAllCustomersAsync();
        Assert.Single(remainingCustomers);
        Assert.Contains(remainingCustomers, c => c.CustomerId == 2);
    }

    [Fact]
    public async Task DeleteCustomerAsync_WithInvalidId_ShouldReturnFalse()
    {
        // Act
        var result = await _customerService.DeleteCustomerAsync(999);

        // Assert
        Assert.False(result);

        // Verify no customers were deleted
        var allCustomers = await _customerService.GetAllCustomersAsync();
        Assert.Equal(2, allCustomers.Count());
    }

    [Fact]
    public async Task CreateCustomerAsync_ShouldLogInformation()
    {
        // Arrange
        var newCustomer = new Customer
        {
            Name = "Test Customer",
            Address = "Test Address",
            Pincode = "12345",
            State = "Test State",
            City = "Test City"
        };

        // Act
        await _customerService.CreateCustomerAsync(newCustomer);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Created new customer with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateCustomerAsync_ShouldLogInformation()
    {
        // Arrange
        var updatedCustomer = new Customer
        {
            Name = "Updated Customer",
            Address = "Updated Address",
            Pincode = "54321",
            State = "Updated State",
            City = "Updated City"
        };

        // Act
        await _customerService.UpdateCustomerAsync(1, updatedCustomer);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Updated customer with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteCustomerAsync_ShouldLogInformation()
    {
        // Act
        await _customerService.DeleteCustomerAsync(1);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Deleted customer with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
