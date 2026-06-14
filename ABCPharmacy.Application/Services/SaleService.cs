using ABCPharmacy.Application.DTOs;
using ABCPharmacy.Application.Exceptions;
using ABCPharmacy.Application.Interfaces;
using ABCPharmacy.Domain.Entities;
using ABCPharmacy.Domain.Repositories;

namespace ABCPharmacy.Application.Services;

public class SaleService : ISaleService
{
    private readonly IMedicineRepository _medicineRepository;
    private readonly ISaleRepository _saleRepository;

    public SaleService(
        IMedicineRepository medicineRepository,
        ISaleRepository saleRepository)
    {
        _medicineRepository = medicineRepository;
        _saleRepository = saleRepository;
    }

    public async Task<Guid> RecordSaleAsync(CreateSaleDto dto)
    {
        if (dto.QuantitySold <= 0)
        {
            throw new BusinessException(
                "Quantity sold must be greater than zero.");
        }

        var medicine = await _medicineRepository.GetByIdAsync(dto.MedicineId);

        if (medicine == null)
        {
            throw new BusinessException(
                "Medicine not found.");
        }

        if (dto.QuantitySold > medicine.Quantity)
        {
            throw new BusinessException(
                "Insufficient stock available.");
        }

        medicine.Quantity -= dto.QuantitySold;

        await _medicineRepository.UpdateAsync(medicine);

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            MedicineId = medicine.Id,
            QuantitySold = dto.QuantitySold,
            UnitPrice = medicine.Price,
            SaleDate = DateTime.UtcNow
        };

        await _saleRepository.AddAsync(sale);

        return sale.Id;
    }

    public async Task<IReadOnlyList<SaleDto>> GetAllAsync()
    {
        var sales = await _saleRepository.GetAllAsync();

        return sales
            .Select(x => new SaleDto
            {
                Id = x.Id,
                MedicineId = x.MedicineId,
                QuantitySold = x.QuantitySold,
                UnitPrice = x.UnitPrice,
                SaleDate = x.SaleDate
            })
            .ToList();
    }
}