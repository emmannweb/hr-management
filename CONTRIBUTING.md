# Contributing to HR Management

Thank you for your interest in contributing to the HR Management project! This document provides guidelines and instructions for contributing.

## Code of Conduct

- Be respectful and inclusive
- Provide constructive feedback
- Focus on the code, not the person
- Help others learn and grow

## How to Contribute

### 1. Report Bugs

**Before submitting a bug report:**

- Check if the issue already exists
- Try to reproduce with the latest code
- Collect relevant information

**Submit a bug report:**

1. Use a clear, descriptive title
2. Describe the exact steps to reproduce
3. Describe observed vs. expected behavior
4. Include screenshots or logs if applicable
5. Mention your environment (OS, .NET version, etc.)

### 2. Suggest Enhancements

- Use a clear, descriptive title
- Provide detailed description of the enhancement
- List some examples of how it works in other applications
- Explain why this enhancement would be useful

### 3. Submit Pull Requests

#### Before You Start

1. Fork the repository
2. Create a new branch for your feature:
   ```bash
   git checkout -b feature/your-feature-name
   ```
3. Create a feature branch from `main`

#### Development Workflow

1. **Set up your local environment:**

   ```bash
   git clone https://github.com/your-fork/HrManagement.git
   cd HrManagement
   dotnet restore
   ```

2. **Create a feature branch:**

   ```bash
   git checkout -b feature/my-new-feature
   ```

3. **Make your changes:**
   - Follow the coding standards (see below)
   - Add tests for new functionality
   - Update documentation as needed
   - Ensure all tests pass

4. **Commit your changes:**

   ```bash
   git add .
   git commit -m "Add: brief description of changes"
   ```

5. **Push to your fork:**

   ```bash
   git push origin feature/my-new-feature
   ```

6. **Create a Pull Request:**
   - Go to the original repository
   - Click "New Pull Request"
   - Select your branch
   - Fill out the PR template
   - Request reviewers

#### PR Guidelines

- **One feature per PR**: Keep PRs focused on a single concern
- **Small PRs are better**: Easier to review and merge
- **Add tests**: All new code must have tests
- **Update docs**: Update README or docs if behavior changes
- **Follow commit message conventions**: See below
- **Link related issues**: Reference issues your PR fixes

#### Commit Message Conventions

Use clear, descriptive commit messages:

```
Add: New feature description
Fix: Bug fix description
Refactor: Code improvement description
Docs: Documentation update
Test: Test addition or fix
Chore: Build, CI, or dependency updates
```

Example:

```
Add: Implement employee pagination in API

- Implements GetPaginatedAsync method
- Adds page number and page size parameters
- Includes unit tests for pagination logic
- Updates Swagger documentation
```

## Coding Standards

### C# Style

Follow Microsoft's [C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions):

```csharp
// Use PascalCase for public members
public class EmployeeService
{
    // Use camelCase for private fields and local variables
    private readonly IEmployeeRepository _employeeRepository;

    // XML documentation for public methods
    /// <summary>
    /// Gets an employee by ID with all related data.
    /// </summary>
    /// <param name="id">The employee ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Employee details or null if not found</returns>
    public async Task<Employee?> GetEmployeeAsync(Guid id, CancellationToken cancellationToken)
    {
        // Implementation
    }
}
```

### Architecture Principles

1. **Dependency Injection**: Use DI for all external dependencies
2. **Single Responsibility**: Each class should have one reason to change
3. **Interface Segregation**: Small, focused interfaces
4. **Don't Repeat Yourself**: Extract common logic into reusable methods
5. **SOLID Principles**: Follow SOLID design principles

### File Organization

```
Layer/
├── ServiceName/
│   ├── ISomethingService.cs
│   ├── SomethingService.cs
│   └── SomethingServiceTests.cs
├── Models/
│   └── Something.cs
└── Exceptions/
    └── SomethingException.cs
```

### Naming Conventions

| Element        | Convention       | Example               |
| -------------- | ---------------- | --------------------- |
| Class          | PascalCase       | `EmployeeService`     |
| Interface      | IPascalCase      | `IEmployeeRepository` |
| Method         | PascalCase       | `GetEmployeesAsync`   |
| Property       | PascalCase       | `IsActive`            |
| Private field  | \_camelCase      | `_context`            |
| Local variable | camelCase        | `employeeCount`       |
| Constant       | UPPER_SNAKE_CASE | `MAX_PAGE_SIZE`       |

## Testing

### Test Requirements

- Write tests for new features
- Maintain or improve code coverage
- Tests should be fast and isolated
- Use descriptive test names

### Test Naming Convention

```csharp
[Fact]
public void GetEmployeeAsync_WithValidId_ReturnsEmployee()
{
    // Arrange
    var employeeId = Guid.NewGuid();

    // Act
    var result = await _employeeService.GetEmployeeAsync(employeeId, CancellationToken.None);

    // Assert
    Assert.NotNull(result);
}
```

### Running Tests

```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter "NamespaceName.ClassName"

# Run with coverage
dotnet test /p:CollectCoverageMetrics=true
```

## Documentation

### Code Documentation

- Add XML documentation to public types and members
- Include parameter descriptions and return values
- Document exceptions that may be thrown

```csharp
/// <summary>
/// Creates a new employee in the system.
/// </summary>
/// <param name="request">The employee creation request</param>
/// <param name="cancellationToken">Cancellation token</param>
/// <returns>The created employee</returns>
/// <exception cref="ArgumentNullException">Thrown when request is null</exception>
public async Task<Employee> CreateEmployeeAsync(
    CreateEmployeeRequest request,
    CancellationToken cancellationToken)
```

### README Updates

Update the README.md if your changes:

- Add new features
- Change API endpoints
- Modify configuration options
- Add new dependencies

## Development Environment

### Required Tools

- .NET 9.0 SDK
- Visual Studio Code or Visual Studio 2022+
- PostgreSQL (or Docker)
- Git

### Recommended Extensions (VS Code)

- C# Dev Kit
- REST Client
- Docker
- GitLens

### Setup Commands

```bash
# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run tests
dotnet test

# Start development server
dotnet run --project src/HrManagement.Presentation

# Create migration
dotnet ef migrations add MigrationName -p src/HrManagement.Infrastructure

# Apply migrations
dotnet ef database update -p src/HrManagement.Infrastructure
```

## Pull Request Review Process

1. **Automated Checks**: GitHub Actions runs build and tests
2. **Code Review**: Maintainers review code quality and standards
3. **Approval**: At least one maintainer approval required
4. **Merge**: PR is merged when all checks pass

## Release Process

1. Update version in project files
2. Update CHANGELOG.md
3. Create release tag
4. Build and publish packages
5. Update release notes

## Questions?

- Check existing issues and discussions
- Read the architecture documentation
- Ask in pull request comments
- Contact maintainers

---

Thank you for contributing! 🎉
