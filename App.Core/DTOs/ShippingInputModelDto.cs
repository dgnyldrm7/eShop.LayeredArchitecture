using System.ComponentModel.DataAnnotations;

namespace App.Core.DTOs
{
    public class ShippingInputModelDto
    {
        [Required(ErrorMessage = "İsim alanı zorunludur.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soy isim alanı zorunludur.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Ülke alanı zorunludur.")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Adres alanı zorunludur.")]
        public string AddressHeaderName { get; set; }

        public string AddressFullName { get; set; }

        [Required(ErrorMessage = "Şehir alanı zorunludur.")]
        public string City { get; set; }

        [Required(ErrorMessage = "İl/eyalet alanı zorunludur.")]
        public string State { get; set; }

        [Required(ErrorMessage = "mahalle alanı zorunludur.")]
        public string Neighborhood { get; set; }

        [Required(ErrorMessage = "Posta kodu alanı zorunludur.")]
        public string ZipCode { get; set; }

        [Required(ErrorMessage = "Telefon alanı zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Email alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lütfen bir ödeme yöntemi seçiniz.")]
        public string PaymentMethod { get; set; }

        public string? IdentityNumber { get; set; }
    }
}