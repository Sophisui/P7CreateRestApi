using P7CreateRestApi.Domain;
using P7CreateRestApi.DTO;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Services.Implementations
{
    public class TradeService : ITradeService
    {
        private readonly IGenericRepository<Trade> _repository;

        public TradeService(IGenericRepository<Trade> repository)
        {
            _repository = repository;
        }

        public IEnumerable<TradeDTO> GetAll()
        {
            return _repository.GetAllAsync().Select(t => ToDTO(t));
        }

        public TradeDTO? GetById(int id)
        {
            var entity = _repository.GetByIdAsync(id);
            return entity == null ? null : ToDTO(entity);
        }

        public TradeDTO Create(CreateTradeDTO dto)
        {
            var entity = new Trade
            {
                Account = dto.Account,
                AccountType = dto.AccountType,
                BuyQuantity = dto.BuyQuantity,
                SellQuantity = dto.SellQuantity,
                BuyPrice = dto.BuyPrice,
                SellPrice = dto.SellPrice,
                TradeDate = dto.TradeDate,
                TradeSecurity = dto.TradeSecurity,
                TradeStatus = dto.TradeStatus,
                Trader = dto.Trader,
                Benchmark = dto.Benchmark,
                Book = dto.Book,
                CreationDate = DateTime.UtcNow
            };
            var created = _repository.AddAsync(entity);
            return ToDTO(created);
        }

        public TradeDTO? Update(int id, UpdateTradeDTO dto)
        {
            var existing = _repository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Account = dto.Account;
            existing.AccountType = dto.AccountType;
            existing.BuyQuantity = dto.BuyQuantity;
            existing.SellQuantity = dto.SellQuantity;
            existing.BuyPrice = dto.BuyPrice;
            existing.SellPrice = dto.SellPrice;
            existing.TradeDate = dto.TradeDate;
            existing.TradeSecurity = dto.TradeSecurity;
            existing.TradeStatus = dto.TradeStatus;
            existing.Trader = dto.Trader;
            existing.Benchmark = dto.Benchmark;
            existing.Book = dto.Book;
            existing.RevisionDate = DateTime.UtcNow;

            var updated = _repository.UpdateAsync(existing);
            return updated == null ? null : ToDTO(updated);
        }

        public void Delete(int id)
        {
            _repository.DeleteAsync(id);
        }

        private static TradeDTO ToDTO(Trade entity)
        {
            return new TradeDTO
            {
                TradeId = entity.TradeId,
                Account = entity.Account,
                AccountType = entity.AccountType,
                BuyQuantity = entity.BuyQuantity,
                SellQuantity = entity.SellQuantity,
                BuyPrice = entity.BuyPrice,
                SellPrice = entity.SellPrice,
                TradeDate = entity.TradeDate,
                TradeSecurity = entity.TradeSecurity,
                TradeStatus = entity.TradeStatus,
                Trader = entity.Trader,
                Benchmark = entity.Benchmark,
                Book = entity.Book,
                CreationDate = entity.CreationDate,
                RevisionDate = entity.RevisionDate
            };
        }
    }
}