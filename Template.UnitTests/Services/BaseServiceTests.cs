using Moq;
using Template.Application.DTOs;
using Template.Application.Mapper.Interfaces;
using Template.Application.Services.Implementations;
using Template.Application.UnitTests.Fixtures;
using Template.Infrastructure.Repositories.Interfaces;
using Template.Infrastructure.UoW.Interfaces;
using Template.Shared.DataStructure.Filters;
using Template.Shared.DataStructure.Pagination;

namespace Template.Application.UnitTests.Services;

public class BaseServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IObjectMapper> _objectMapperMock = new();
    private readonly Mock<IBaseRepository<TestEntity>> _baseRepositoryMock = new();
    private readonly BaseService<TestRequest, TestResponse, TestEntity> _testService;

    public BaseServiceTests()
    {
        _unitOfWorkMock
            .Setup(uow => uow.GetRepository<TestEntity>())
            .Returns(_baseRepositoryMock.Object);
        _unitOfWorkMock
            .Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((int)default);
        _testService = 
            BaseServiceFixture.CreateTestService(
                _unitOfWorkMock.Object, 
                _objectMapperMock.Object);
    }

    [Fact]
    public async Task CreateAsync_RequestIsCorrect_ReturnsResultSuccess()
    {
        var request = BaseServiceFixture.CreateTestRequest();
        var response = BaseServiceFixture.CreateTestResponse(id: request.Id);
        var entity = BaseServiceFixture.CreateTestEntity(id: request.Id);
        _objectMapperMock
            .Setup(m => m.Map<TestRequest, TestEntity>(It.IsAny<TestRequest>()))
            .Returns(entity);
        _objectMapperMock
            .Setup(m => m.Map<TestEntity, TestResponse>(It.IsAny<TestEntity>()))
            .Returns(response);
        _baseRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<TestEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        Result<TestResponse> result = 
            await _testService.CreateAsync(request);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Item);
        Assert.Equal(response.Id, result.Item.Id);
        Assert.Equal(response.TestString, result.Item.TestString);
    }

    [Fact]
    public async Task DeleteAsync_IdWasNotFound_ReturnsResultFailure()
    {
        _baseRepositoryMock
            .Setup(
                r => r.DeleteAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        var failureId = Guid.NewGuid();

        Result result = 
            await _testService.DeleteAsync(failureId);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            $"Item with id '{failureId}' could not be found.",
            result.ErrorMessage);
    }

    [Fact]
    public async Task DeleteAsync_IdWasFound_ReturnsResultSuccess()
    {
        _baseRepositoryMock
            .Setup(
                r => r.DeleteAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var successId = Guid.NewGuid();

        Result result =
            await _testService.DeleteAsync(successId);

        Assert.True(result.IsSuccess);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task GetAsync_IdWasNotFound_ReturnsResultFailure()
    {
        _baseRepositoryMock
            .Setup(
                r => r.GetAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TestEntity?)null);
        var failureId = Guid.NewGuid();

        Result<TestResponse> result =
            await _testService.GetAsync(failureId);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            $"Item with id '{failureId}' could not be found.",
            result.ErrorMessage);
    }

    [Fact]
    public async Task GetAsync_IdWasFound_ReturnsResultSuccess()
    {
        var successId = Guid.NewGuid();
        var entity = BaseServiceFixture.CreateTestEntity(id: successId);
        var response = BaseServiceFixture.CreateTestResponse(id: entity.Id);
        _baseRepositoryMock
            .Setup(
                r => r.GetAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        _objectMapperMock
            .Setup(m => m.Map<TestEntity, TestResponse>(It.IsAny<TestEntity>()))
            .Returns(response);

        Result result =
            await _testService.GetAsync(successId);

        Assert.True(result.IsSuccess);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task GetAllAsync_InputsAreOk_ReturnsResultSuccess()
    {
        var entity = BaseServiceFixture.CreateTestEntity();
        var response = BaseServiceFixture.CreateTestResponse(id: entity.Id);
        var entityPaginatedResult =
            new PaginatedResult<TestEntity>(
                new List<TestEntity> { entity },
                page: 1,
                pageSize: 10,
                totalCount: 10);
        var responsePaginatedResult =
            new PaginatedResult<TestResponse>(
                new List<TestResponse> { response },
                page: 1,
                pageSize: 10,
                totalCount: 10);
        _baseRepositoryMock
            .Setup(
                r => r.GetAllAsync(
                    It.IsAny<BaseFilters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entityPaginatedResult);
        _objectMapperMock
            .Setup(
            m => m.Map<PaginatedResult<TestEntity>, PaginatedResult<TestResponse>>(
                It.IsAny<PaginatedResult<TestEntity>>()))
            .Returns(responsePaginatedResult);

        var result =
            await _testService.GetAllAsync(BaseServiceFixture.CreateFilters());

        Assert.True(result.IsSuccess);
        Assert.Null(result.ErrorMessage);
        Assert.NotNull(result.Item);
        Assert.NotEmpty(result.Item.Items);
        Assert.Equal(
            responsePaginatedResult.Items[0].Id,
            result.Item.Items[0].Id);
        Assert.Equal(
            responsePaginatedResult.Items[0].TestString,
            result.Item.Items[0].TestString);
    }

    [Fact]
    public async Task UpdateAsync_IdWasNotFound_ReturnsResultFailure()
    {
        var failureId = Guid.NewGuid();
        var request = BaseServiceFixture.CreateTestRequest(id: failureId);
        var entity = BaseServiceFixture.CreateTestEntity(id: request.Id);
        _objectMapperMock
            .Setup(m => m.Map<TestRequest, TestEntity>(It.IsAny<TestRequest>()))
            .Returns(entity);
        _baseRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Guid>(), 
                It.IsAny<TestEntity>(), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TestEntity?)null);

        Result<TestResponse> result =
            await _testService.UpdateAsync(failureId, request);

        Assert.False(result.IsSuccess);
        Assert.Equal(
            $"Item with id '{failureId}' could not be found.",
            result.ErrorMessage);
    }

    [Fact]
    public async Task UpdateAsync_IdWasFound_ReturnsResultSuccess()
    {
        var successId = Guid.NewGuid();
        var request = BaseServiceFixture.CreateTestRequest(id: successId);
        var response = BaseServiceFixture.CreateTestResponse(id: request.Id);
        var entity = BaseServiceFixture.CreateTestEntity(id: request.Id);
        _objectMapperMock
            .Setup(m => m.Map<TestRequest, TestEntity>(It.IsAny<TestRequest>()))
            .Returns(entity);
        _objectMapperMock
            .Setup(m => m.Map<TestEntity, TestResponse>(It.IsAny<TestEntity>()))
            .Returns(response);
        _baseRepositoryMock
            .Setup(r => r.UpdateAsync(
                It.IsAny<Guid>(),
                It.IsAny<TestEntity>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        Result<TestResponse> result =
            await _testService.UpdateAsync(successId, request);

        Assert.True(result.IsSuccess);
        Assert.Null(result.ErrorMessage);
        Assert.NotNull(result.Item);
        Assert.Equal(response.Id, result.Item.Id);
        Assert.Equal(response.TestString, result.Item.TestString);
    }
}
