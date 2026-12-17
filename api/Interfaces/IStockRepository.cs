using api.DTOs.Stock;
using api.Helpers;
using api.Models;

namespace api.Interfaces;

public interface IStockRepository
{
    public Task<List<Stock>> GetAllAsync(QueryObject queryObject);
    public Task<Stock?> GetByIdAsync(int id);
    public Task<Stock> CreateAsync(Stock stockModel);
    public Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto);
    public Task<Stock?> DeleteAsync(int id);
    public Task<bool> StockExists(int id);

}