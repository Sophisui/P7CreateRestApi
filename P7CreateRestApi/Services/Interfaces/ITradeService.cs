using P7CreateRestApi.DTO;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface ITradeService
        : IGenericService<TradeDTO, CreateTradeDTO, UpdateTradeDTO>
    { }
}