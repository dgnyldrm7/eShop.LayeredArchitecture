using App.Core.Entities.SellerManagment;

namespace App.Core.Interfaces.Services.SellerManagement
{
    public interface IContactService
    {
        Task<IEnumerable<Contact>> GetAllContactsAsync();
        Task<Contact?> GetContactByIdAsync(int id);
        Task AddContactAsync(Contact contact);
        Task DeleteContactAsync(int id);
    }
}
