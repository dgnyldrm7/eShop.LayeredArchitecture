using System.ComponentModel.DataAnnotations;

namespace App.Core.Enums
{
    public enum PaymentMethod
    {
        [Display(Name = "Kredi Kartı")]
        CreditCard,

        [Display(Name = "Banka Kartı")]
        DebitCard,

        PayTR
    }
}