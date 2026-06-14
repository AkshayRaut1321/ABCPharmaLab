using ABCPharmacy.Api.Controllers;
using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ABCPharmacy.Api.Tests;

[TestFixture]
public class MedicinesControllerTests
{
    private Mock<IMedicineService> _medicineServiceMock;
    private MedicinesController _controller;

    [SetUp]
    public void Setup()
    {
        _medicineServiceMock =
            new Mock<IMedicineService>();

        _controller =
            new MedicinesController(
                _medicineServiceMock.Object);
    }

    [Test]
    public async Task Get_Should_Return_Ok()
    {
        var medicines = new List<MedicineDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                FullName = "Paracetamol",
                Brand = "ABC"
            }
        };

        _medicineServiceMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(medicines);

        var result = await _controller.Get();

        result.Should().BeOfType<OkObjectResult>();

        var okResult = (OkObjectResult)result;

        okResult.Value.Should().BeEquivalentTo(medicines);
    }

    [Test]
    public async Task Get_By_Id_Should_Return_NotFound()
    {
        _medicineServiceMock
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((MedicineDto?)null);

        var result =
            await _controller.Get(Guid.NewGuid());

        result.Should().BeOfType<NotFoundResult>();
    }

    [Test]
    public async Task Create_Should_Return_Created()
    {
        var id = Guid.NewGuid();

        var dto = new CreateMedicineDto
        {
            FullName = "Paracetamol",
            Brand = "ABC",
            Price = 10,
            Quantity = 100,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };

        _medicineServiceMock
            .Setup(x => x.AddAsync(dto))
            .ReturnsAsync(id);

        var result =
            await _controller.Create(dto);

        result.Should()
            .BeOfType<CreatedAtActionResult>();

        var created =
            (CreatedAtActionResult)result;

        created.Value.Should().Be(id);
    }
}