using App.Core.Entities;
using App.Core.Interfaces;
using App.Core.Interfaces.Services;

namespace App.Services.Services
{
    public class ExternalConstantService : IExternalConstant
    {
        private readonly IGenericRepository<ExternalConstant> _repository;

        public ExternalConstantService(IGenericRepository<ExternalConstant> repository)
        {
            _repository = repository;
        }

        public Task<IQueryable<ExternalConstant>> GetExternalConstantsQueryAsync()
        {
            return _repository.GetQueryable();
        }
    }
}