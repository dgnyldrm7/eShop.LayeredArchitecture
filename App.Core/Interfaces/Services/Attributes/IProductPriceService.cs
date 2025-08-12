namespace App.Core.Interfaces.Services.Attributes
{
    public interface IProductPriceService
    {
        Task<decimal?> GetPriceAsync(int productId, int optionId);
    }
}
