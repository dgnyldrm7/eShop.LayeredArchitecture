using App.Core.Entities;
using App.Core.Interfaces;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services
{
    public class ExternalConstantService : IExternalConstant
    {
        private readonly IGenericRepository<ExternalConstant> _repository;
        private readonly IUnitOfWork unitOfWork;
        public ExternalConstantService(IGenericRepository<ExternalConstant> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public Task<IQueryable<ExternalConstant>> GetExternalConstantsQueryAsync()
        {
            return _repository.GetQueryable();
        }

        public async Task UpdateExternalConstants(ExternalConstant externalConstant)
        {
            _repository.Update(externalConstant);

            await unitOfWork.SaveChangesAsync();
        }
    }
}