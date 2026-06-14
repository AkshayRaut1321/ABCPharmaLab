using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Infrastructure.Persistence;
using ABCPharmacy.Infrastructure.Repositories;
using FluentAssertions;

namespace ABCPharmacy.Infrastructure.Tests.Repositories;

[TestFixture]
public class SaleRepositoryTests
{
    private SaleRepository _repository;

    [SetUp]
    public void Setup()
    {
        Directory.CreateDirectory("Storage");
        File.WriteAllText(Constants.SalesStoragePath, "[]");

        _repository = new SaleRepository(
            new JsonFileStorage());
    }

    [Test]
    public async Task AddAsync_Should_Save_Sale()
    {
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            MedicineId = Guid.NewGuid(),
            QuantitySold = 5,
            UnitPrice = 10
        };

        await _repository.AddAsync(sale);

        var result = await _repository.GetAllAsync();

        result.Should().ContainSingle();
    }

    [Test]
    public async Task GetAllAsync_Should_Return_Sales()
    {
        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            MedicineId = Guid.NewGuid(),
            QuantitySold = 5,
            UnitPrice = 10
        };

        await _repository.AddAsync(sale);

        var result = await _repository.GetAllAsync();

        result.Count.Should().BeGreaterThan(0);
    }
}