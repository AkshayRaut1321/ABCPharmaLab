using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Exceptions;
using ABCPharmacy.Application.Services;
using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Domain.Repositories;
using FluentAssertions;
using Moq;
using NUnit.Framework;

namespace ABCPharmacy.Application.Tests.Services;

[TestFixture]
public class SaleServiceTests
{
    private Mock<IMedicineRepository> _medicineRepositoryMock;
    private Mock<ISaleRepository> _saleRepositoryMock;
    private SaleService _service;

    [SetUp]
    public void Setup()
    {
        _medicineRepositoryMock =
            new Mock<IMedicineRepository>();

        _saleRepositoryMock =
            new Mock<ISaleRepository>();

        _service = new SaleService(
            _medicineRepositoryMock.Object,
            _saleRepositoryMock.Object);
    }

    [Test]
    public async Task RecordSaleAsync_Should_Reduce_Stock()
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            Name = "Paracetamol",
            Quantity = 100,
            Price = 10
        };

        var dto = new CreateSaleDto
        {
            MedicineId = medicine.Id,
            QuantitySold = 20
        };

        _medicineRepositoryMock
            .Setup(x => x.GetByIdAsync(medicine.Id))
            .ReturnsAsync(medicine);

        var result = await _service.RecordSaleAsync(dto);

        result.Should().NotBe(Guid.Empty);

        medicine.Quantity.Should().Be(80);

        _medicineRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Medicine>()),
            Times.Once);

        _saleRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Sale>()),
            Times.Once);
    }

    [Test]
    public void RecordSaleAsync_Should_Throw_When_Quantity_Is_Zero()
    {
        var dto = new CreateSaleDto
        {
            MedicineId = Guid.NewGuid(),
            QuantitySold = 0
        };

        Func<Task> act = async () =>
            await _service.RecordSaleAsync(dto);

        act.Should()
            .ThrowAsync<BusinessException>();
    }

    [Test]
    public void RecordSaleAsync_Should_Throw_When_Medicine_Not_Found()
    {
        var dto = new CreateSaleDto
        {
            MedicineId = Guid.NewGuid(),
            QuantitySold = 5
        };

        _medicineRepositoryMock
            .Setup(x => x.GetByIdAsync(dto.MedicineId))
            .ReturnsAsync((Medicine?)null);

        Func<Task> act = async () =>
            await _service.RecordSaleAsync(dto);

        act.Should()
            .ThrowAsync<BusinessException>();
    }

    [Test]
    public void RecordSaleAsync_Should_Throw_When_Stock_Insufficient()
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            Quantity = 5
        };

        var dto = new CreateSaleDto
        {
            MedicineId = medicine.Id,
            QuantitySold = 10
        };

        _medicineRepositoryMock
            .Setup(x => x.GetByIdAsync(medicine.Id))
            .ReturnsAsync(medicine);

        Func<Task> act = async () =>
            await _service.RecordSaleAsync(dto);

        act.Should()
            .ThrowAsync<BusinessException>();
    }

    [Test]
    public async Task GetAllAsync_Should_Return_Sales()
    {
        var sales = new List<Sale>
        {
            new()
            {
                Id = Guid.NewGuid(),
                QuantitySold = 10,
                UnitPrice = 10
            }
        };

        _saleRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(sales);

        var result = await _service.GetAllAsync();

        result.Should().HaveCount(1);
    }
}