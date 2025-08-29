using App.Core.Entities.ProductManagment;
using App.Core.Entities.ReturnManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ReturnRequestManagment;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace App.Services.Services.ReturnReq
{
    public class ReturnRequestService : IReturnRequestService
    {
        private readonly IGenericRepository<ReturnRequest> genericRepository;
        private readonly IUnitOfWork unitOfWork;

        public ReturnRequestService(IGenericRepository<ReturnRequest> genericRepository, IUnitOfWork unitOfWork)
        {
            this.genericRepository = genericRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task AddReturnRequestAsync(ReturnRequest returnRequest)
        {
            var exist = await (await genericRepository.GetQueryable())
                .AnyAsync(x => x.OrderItemId == returnRequest.OrderItemId);

            if (exist)
            {
                throw new InvalidOperationException("Bu sipariş kalemi için zaten bir iade talebi mevcut.");
            }

            genericRepository.Add(returnRequest);

            await unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteReturnRequestAsync(int id)
        {
            genericRepository.Delete(id);

            await unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<ReturnRequest>> GetAllReturnRequestsAsync()
        {

            return await (await genericRepository.GetQueryable())
                .Include(x => x.AppUser)
                .Include(x => x.OrderItem)
                    .ThenInclude(x => x.Product)
                .ToListAsync();
        }

        public async Task<ReturnRequest?> GetReturnRequestByIdAsync(int id)
        {
            return await genericRepository.GetByIdAsync(id);
        }

        public async Task UpdateReturnRequestAsync(ReturnRequest returnRequest)
        {
            genericRepository.Update(returnRequest);

            await unitOfWork.SaveChangesAsync();
        }
    }
}
