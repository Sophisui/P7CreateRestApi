using P7CreateRestApi.DTO;
using P7CreateRestApi.Domain;
using P7CreateRestApi.Repositories.Interfaces;
using P7CreateRestApi.Services.Interfaces;

namespace P7CreateRestApi.Services.Implementations
{
    public class BidListService : IBidListService
    {
        private readonly IGenericRepository<BidList> _repository;

        public BidListService(IGenericRepository<BidList> repository)
        {
            _repository = repository;
        }

        public IEnumerable<BidListDTO> GetAll()
        {
            return _repository.GetAllAsync().Select(b => ToDTO(b));
        }

        public BidListDTO? GetById(int id)
        {
            var entity = _repository.GetByIdAsync(id);
            return entity == null ? null : ToDTO(entity);
        }

        public BidListDTO Create(CreateBidListDTO dto)
        {
            var entity = new BidList
            {
                Account = dto.Account,
                BidType = dto.BidType,
                BidQuantity = dto.BidQuantity,
                AskQuantity = dto.AskQuantity,
                Bid = dto.Bid,
                Ask = dto.Ask,
                Benchmark = dto.Benchmark,
                BidListDate = dto.BidListDate,
                Commentary = dto.Commentary,
                CreationDate = DateTime.UtcNow
            };
            var created = _repository.AddAsync(entity);
            return ToDTO(created);
        }

        public BidListDTO? Update(int id, UpdateBidListDTO dto)
        {
            var existing = _repository.GetByIdAsync(id);
            if (existing == null)
                return null;

            existing.Account = dto.Account;
            existing.BidType = dto.BidType;
            existing.BidQuantity = dto.BidQuantity;
            existing.AskQuantity = dto.AskQuantity;
            existing.Bid = dto.Bid;
            existing.Ask = dto.Ask;
            existing.Benchmark = dto.Benchmark;
            existing.BidListDate = dto.BidListDate;
            existing.Commentary = dto.Commentary;
            existing.RevisionDate = DateTime.UtcNow;

            var updated = _repository.UpdateAsync(existing);
            return updated == null ? null : ToDTO(updated);
        }

        public void Delete(int id)
        {
            _repository.DeleteAsync(id);
        }

        private static BidListDTO ToDTO(BidList entity)
        {
            return new BidListDTO
            {
                Id = entity.BidListId,
                Account = entity.Account,
                BidType = entity.BidType,
                BidQuantity = entity.BidQuantity,
                AskQuantity = entity.AskQuantity,
                Bid = entity.Bid,
                Ask = entity.Ask,
                Benchmark = entity.Benchmark,
                BidListDate = entity.BidListDate,
                Commentary = entity.Commentary
            };
        }
    }
}