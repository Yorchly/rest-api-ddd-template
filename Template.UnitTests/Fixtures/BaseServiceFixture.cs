using Template.Application.DTOs;
using Template.Application.Mapper.Interfaces;
using Template.Application.Services.Implementations;
using Template.Domain.Models;
using Template.Infrastructure.UoW.Interfaces;
using Template.Shared.DataStructure.Filters;

namespace Template.Application.UnitTests.Fixtures;

public class BaseServiceFixture
{
    public static TestResponse CreateTestResponse(
        Guid? id = null, 
        string? testString = null) =>
        new() 
        {
            Id = id ?? Guid.NewGuid(),
            TestString = testString ?? "This is a test string for fixture" 
        };

    public static TestRequest CreateTestRequest(
        Guid? id = null,
        string? testString = null) =>
        new()
        {
            Id = id ?? Guid.NewGuid(),
            TestString = testString ?? "This is a test string for fixture"
        };

    public static TestEntity CreateTestEntity(
        Guid? id = null,
        string? testString = null) =>
        new()
        {
            Id = id ?? Guid.NewGuid(),
            TestString = testString ?? "This is a test string for fixture"
        };

    public static TestService CreateTestService(IUnitOfWork unitOfWork, IObjectMapper mapper) =>
        new(unitOfWork, mapper);

    public static BaseFilters CreateFilters() =>
        new TestFilters();
}

public class TestResponse : BaseResponse
{
    public string TestString { get; set; } = string.Empty;
}

public class TestRequest : BaseRequest
{
    public string TestString { get; set; } = string.Empty;
}

public class TestEntity : BaseModel
{
    public string TestString { get; set; } = string.Empty;
}

public class TestService : BaseService<TestRequest, TestResponse, TestEntity>
{
    public TestService(
        IUnitOfWork unitOfWork, IObjectMapper mapper) : 
        base(unitOfWork, mapper)
    {
    }
}

public class TestFilters : BaseFilters
{

}
