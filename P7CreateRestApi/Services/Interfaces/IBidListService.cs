using P7CreateRestApi.DTO;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface IBidListService
    {
        IEnumerable<BidListDTO> GetAll();
        BidListDTO? GetById(int id);
        BidListDTO Create(CreateBidListDTO dto);
        BidListDTO? Update(int id, UpdateBidListDTO dto);
        void Delete(int id);
    }
}