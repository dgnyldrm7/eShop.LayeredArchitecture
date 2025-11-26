using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace App.Core.DTOs.Payment
{
    public class AddressRequestInputDto
    {
        [Required(ErrorMessage = "E-posta gerekli.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "Email Adresi*")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Telefon gerekli.")]
        [RegularExpression(@"^5\d{9}$", ErrorMessage = "Telefon 5XXXXXXXXX formatında olmalı.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Ad Soyad gerekli.")]
        [Display(Name = "Ad Soyad*")]
        public string Fullname { get; set; }

        [Required(ErrorMessage = "Adres Başlığı gerekli.")]
        [Display(Name = "Adres Başlığı*")]
        public string Title { get; set; }

        [Required(ErrorMessage = "İl gerekli.")]
        public string City { get; set; }

        [Required(ErrorMessage = "İlçe gerekli.")]
        public string District { get; set; }

        [Required(ErrorMessage = "Mahalle gerekli.")]
        public string Neighborhood { get; set; }

        [Required(ErrorMessage = "Açık adresiniz gereklidir.")]
        [Display(Name = "Açık Adres*")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Posta kodu gerekli.")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "Posta kodu 5 haneli olmalıdır.")]
        [Display(Name = "Posta Kodu*")]
        public string Zipcode { get; set; }

        [Required(ErrorMessage = "TC kimlik gerekli.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "TC kimlik 11 haneli olmalıdır.")]
        [Display(Name = "TC Kimlik Numarası*")]
        public string Tc { get; set; }
    }
}
