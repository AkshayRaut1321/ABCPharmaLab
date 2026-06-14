using ABCPharmacy.Api.Controllers;
using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace ABCPharmacy.Api.Tests;

[TestFixture]
public class SalesControllerTests
{
    private Mock<ISaleService> _saleServiceMock;
    private SalesController _controller;

    [SetUp]
    public void Setup()
    {
        _saleServiceMock =
            new Mock<ISaleService>();

        _controller =
            new SalesController(
                _saleServiceMock.Object);
    }

    [Test]
    public async Task Get_Should_Return_Ok()
    {
        var sales = new List<SaleDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                QuantitySold = 5,
                UnitPrice = 10
            }
        };

        _saleServiceMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(sales);

        var result = await _controller.Get();

        result.Should().BeOfType<OkObjectResult>();

        var okResult = (OkObjectResult)result;

        okResult.Value.Should().BeEquivalentTo(sales);
    }

    [Test]
    public async Task Create_Should_Return_Ok()
    {
        var id = Guid.NewGuid();

        var dto = new CreateSaleDto
        {
            MedicineId = Guid.NewGuid(),
            QuantitySold = 5
        };

        _saleServiceMock
            .Setup(x => x.RecordSaleAsync(dto))
            .ReturnsAsync(id);

        var result =
            await _controller.Create(dto);

        result.Should().BeOfType<OkObjectResult>();

        var okResult =
            (OkObjectResult)result;

        okResult.Value.Should().Be(id);
    }
}