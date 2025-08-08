using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;

namespace App.Services.Services.Seller
{
    public class AddProductService
    {
        private readonly IProductAttribute productAttribute;
        private readonly IProductAttributeOption optionAttribute;
        private readonly IProductAttributeValue productAttributeValue;
        private readonly IProductService productService;


        public AddProductService(IProductAttribute productAttribute, IProductAttributeOption optionAttribute, IProductAttributeValue productAttributeValue, IProductService productService)
        {
            this.productAttribute = productAttribute;
            this.optionAttribute = optionAttribute;
            this.productAttributeValue = productAttributeValue;
            this.productService = productService;
        }



        //Bu metot çağrıldığında, otomatik olarak ürün eklemesi yapar.
        public void Add()
        {

        }

    }
}
