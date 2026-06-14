using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Exceptions;
using ABCPharmacy.Application.Services;
using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Domain.Repositories;
using FluentAssertions;
using Moq;

namespace ABCPharmacy.Application.Tests.Services;

[TestFixture]
public class MedicineServiceTests
{
    private Mock<IMedicineRepository> _medicineRepositoryMock;
    private MedicineService _service;

    [SetUp]
    public void Setup()
    {
        _medicineRepositoryMock = new Mock<IMedicineRepository>();

        _service = new MedicineService(
            _medicineRepositoryMock.Object);
    }

    [Test]
    public async Task AddAsync_Should_Add_Medicine_When_Valid()
    {
        var dto = new CreateMedicineDto
        {
            FullName = "Paracetamol",
            Brand = "ABC",
            Notes = "Test",
            Quantity = 100,
            Price = 10.50m,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };

        _medicineRepositoryMock
            .Setup(x => x.GetByNameAsync(dto.FullName))
            .ReturnsAsync((Medicine?)null);

        var id = await _service.AddAsync(dto);

        id.Should().NotBe(Guid.Empty);

        _medicineRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Medicine>()),
            Times.Once);
    }

    [Test]
    public void AddAsync_Should_Throw_When_Name_Empty()
    {
        var dto = new CreateMedicineDto
        {
            FullName = "",
            Brand = "ABC",
            Price = 10.50m,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };

        Func<Task> act = async () =>
            await _service.AddAsync(dto);

        act.Should()
            .ThrowAsync<BusinessException>();
    }

    [Test]
    public void AddAsync_Should_Throw_When_Medicine_Already_Exists()
    {
        var dto = new CreateMedicineDto
        {
            FullName = "Paracetamol",
            Brand = "ABC",
            Price = 10.50m,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };

        _medicineRepositoryMock
            .Setup(x => x.GetByNameAsync(dto.FullName))
            .ReturnsAsync(new Medicine());

        Func<Task> act = async () =>
            await _service.AddAsync(dto);

        act.Should()
            .ThrowAsync<BusinessException>();
    }

    [Test]
    public async Task GetAllAsync_Should_Return_Medicines()
    {
        var medicines = new List<Medicine>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Paracetamol",
                Brand = "ABC",
                Price = 10,
                Quantity = 50,
                ExpiryDate = DateTime.UtcNow.AddDays(30)
            }
        };

        _medicineRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(medicines);

        var result = await _service.GetAllAsync();

        result.Should().HaveCount(1);
        result[0].FullName.Should().Be("Paracetamol");
    }

    [Test]
    public async Task GetByIdAsync_Should_Return_Medicine()
    {
        var id = Guid.NewGuid();

        _medicineRepositoryMock
            .Setup(x => x.GetByIdAsync(id))
            .ReturnsAsync(new Medicine
            {
                Id = id,
                Name = "Paracetamol",
                Brand = "ABC",
                Price = 10,
                Quantity = 50,
                ExpiryDate = DateTime.UtcNow.AddDays(30)
            });

        var result = await _service.GetByIdAsync(id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
    }
}