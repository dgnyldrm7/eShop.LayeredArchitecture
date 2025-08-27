using App.Core.Entities;

namespace App.Core.Interfaces.Services
{
    public interface IExternalConstant
    {
        Task<IQueryable<ExternalConstant>> GetExternalConstantsQueryAsync();
        Task UpdateExternalConstants(ExternalConstant externalConstant);
    }
}
