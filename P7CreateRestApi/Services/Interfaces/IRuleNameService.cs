using P7CreateRestApi.DTO;

namespace P7CreateRestApi.Services.Interfaces
{
    public interface IRuleNameService
        : IGenericService<RuleNameDTO, CreateRuleNameDTO, UpdateRuleNameDTO>
    { }
}