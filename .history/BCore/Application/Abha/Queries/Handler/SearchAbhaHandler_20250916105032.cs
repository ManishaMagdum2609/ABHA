using Backend.Core.Application.Abha.Queries;
using Backend.Core.Domain.Model;
using Backend.Core.Application.Interfaces;

namespace Backend.Core.Application.Abha.Queries.Handler
{
    public class SearchAbhaHandler
    {
        private readonly IAbhaLoginService _service;

        public SearchAbhaHandler(IAbhaLoginService service)
        {
            _service = service;
        }

        public async Task<List<AbhaAccount>> Handle(SearchAbhaQuery query)
        {
            return await _service.SearchAbhaAsync(query.Mobile);
        }
    }
}
