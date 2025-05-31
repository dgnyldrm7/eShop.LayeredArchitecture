using App.Core.Entities.SellerManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.SellerManagement;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services.Seller
{
    public class ContactService : IContactService
    {
        private readonly IGenericRepository<Contact> _contactRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ContactService(IGenericRepository<Contact> contactRepository, IUnitOfWork unitOfWork)
        {
            _contactRepository = contactRepository;
            _unitOfWork = unitOfWork;
        }

        public Task AddContactAsync(Contact contact)
        {
            if (contact == null)
            {
                throw new ArgumentNullException(nameof(contact), "Contact cannot be null");
            }
            _contactRepository.Add(contact);
            return _unitOfWork.SaveChangesAsync(default);
        }

        public Task DeleteContactAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid contact ID", nameof(id));
            }
            _contactRepository.Delete(id);
            return _unitOfWork.SaveChangesAsync(default);
        }

        public Task<IEnumerable<Contact>> GetAllContactsAsync()
        {
            return _contactRepository.GetAllAsync();
        }

        public Task<Contact?> GetContactByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid contact ID", nameof(id));
            }
            return _contactRepository.GetByIdAsync(id);
        }
    }
}
