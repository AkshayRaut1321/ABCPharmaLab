using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Infrastructure.Persistence;
using ABCPharmacy.Infrastructure.Repositories;
using FluentAssertions;

namespace ABCPharmacy.Infrastructure.Tests.Repositories;

[TestFixture]
public class MedicineRepositoryTests
{
    private MedicineRepository _repository;

    [SetUp]
    public void Setup()
    {
        Directory.CreateDirectory("Storage");
        File.WriteAllText(Constants.MedicinesStoragePath, "[]");

        _repository = new MedicineRepository(
            new JsonFileStorage());
    }

    [Test]
    public async Task AddAsync_Should_Save_Medicine()
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            Name = "Paracetamol",
            Brand = "ABC",
            Quantity = 100,
            Price = 10,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };

        await _repository.AddAsync(medicine);

        var result = await _repository.GetAllAsync();

        result.Should().ContainSingle();
    }

    [Test]
    public async Task GetByIdAsync_Should_Return_Medicine()
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            Name = "Paracetamol",
            Brand = "ABC",
            Quantity = 100,
            Price = 10,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };

        await _repository.AddAsync(medicine);

        var result =
            await _repository.GetByIdAsync(medicine.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(medicine.Id);
    }

    [Test]
    public async Task UpdateAsync_Should_Update_Medicine()
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            Name = "Old",
            Brand = "ABC",
            Quantity = 100,
            Price = 10,
            ExpiryDate = DateTime.UtcNow.AddDays(30)
        };

        await _repository.AddAsync(medicine);

        medicine.Name = "Updated";

        await _repository.UpdateAsync(medicine);

        var result =
            await _repository.GetByIdAsync(medicine.Id);

        result!.Name.Should().Be("Updated");
    }
}