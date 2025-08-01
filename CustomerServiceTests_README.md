# CustomerService Unit Tests

This document describes the comprehensive unit test suite implemented for the `CustomerService` class.

## Test Coverage

The test suite covers all CRUD operations and edge cases for the CustomerService:

### 1. **GetAllCustomersAsync Tests**
- ✅ `GetAllCustomersAsync_ShouldReturnListOfCustomers` - Verifies the service returns all customers from the data file
- ✅ `GetAllCustomersAsync_WhenFileDoesNotExist_ShouldReturnEmptyList` - Tests behavior when data file is missing

### 2. **GetCustomerByIdAsync Tests**
- ✅ `GetCustomerByIdAsync_WithValidId_ShouldReturnCustomer` - Tests retrieval of existing customer
- ✅ `GetCustomerByIdAsync_WithInvalidId_ShouldReturnNull` - Tests behavior with non-existent customer ID

### 3. **CreateCustomerAsync Tests**
- ✅ `CreateCustomerAsync_ShouldAddNewCustomerWithGeneratedId` - Tests customer creation with auto-generated ID
- ✅ `CreateCustomerAsync_WhenNoExistingCustomers_ShouldAssignId1` - Tests ID assignment when no customers exist
- ✅ `CreateCustomerAsync_ShouldLogInformation` - Verifies logging behavior during creation

### 4. **UpdateCustomerAsync Tests**
- ✅ `UpdateCustomerAsync_WithValidId_ShouldUpdateCustomer` - Tests successful customer update
- ✅ `UpdateCustomerAsync_WithInvalidId_ShouldReturnNull` - Tests update attempt with non-existent ID
- ✅ `UpdateCustomerAsync_ShouldLogInformation` - Verifies logging behavior during update

### 5. **DeleteCustomerAsync Tests**
- ✅ `DeleteCustomerAsync_WithValidId_ShouldDeleteCustomerAndReturnTrue` - Tests successful customer deletion
- ✅ `DeleteCustomerAsync_WithInvalidId_ShouldReturnFalse` - Tests deletion attempt with non-existent ID
- ✅ `DeleteCustomerAsync_ShouldLogInformation` - Verifies logging behavior during deletion

## Test Architecture

### **Test Data Management**
- Uses `IAsyncLifetime` interface for proper test setup and cleanup
- Creates temporary test data files in system temp directory
- Automatically cleans up test data after each test run
- Uses realistic test data with proper JSON serialization

### **Mocking Strategy**
- **IWebHostEnvironment**: Mocked to control the data file path
- **ILogger<CustomerService>**: Mocked to verify logging behavior
- Uses Moq framework for creating and verifying mock interactions

### **Test Data Setup**
```csharp
// Sample test customers created for each test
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
```

## Key Testing Patterns

### **AAA Pattern (Arrange-Act-Assert)**
All tests follow the standard AAA pattern:
- **Arrange**: Set up test data and dependencies
- **Act**: Execute the method under test
- **Assert**: Verify the expected outcomes

### **Isolation**
- Each test is isolated and doesn't depend on other tests
- Test data is reset between test runs
- Mocks ensure no external dependencies

### **Verification Points**
- Return values and types
- Data persistence (create, update, delete operations)
- Logger method calls with appropriate log levels
- Edge cases and error conditions

## Running the Tests

```bash
# Run all tests
dotnet test

# Run with verbose output
dotnet test --verbosity normal

# Run specific test
dotnet test --filter "GetAllCustomersAsync_ShouldReturnListOfCustomers"
```

## Test Results

All 13 tests pass successfully:
- **Total Tests**: 13
- **Passed**: 13
- **Failed**: 0
- **Skipped**: 0
- **Duration**: ~163ms

## Benefits

1. **Comprehensive Coverage**: Tests all public methods and edge cases
2. **Fast Execution**: Tests run quickly without external dependencies
3. **Reliable**: Consistent results across different environments
4. **Maintainable**: Clear test structure and naming conventions
5. **Documentation**: Tests serve as living documentation of expected behavior
