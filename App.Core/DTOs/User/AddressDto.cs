using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; // Added for JsonPropertyName

namespace App.Core.DTOs.User
{
    public class AddressDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Adres başlığı zorunludur")]
        [StringLength(50, ErrorMessage = "Adres başlığı en fazla 50 karakter olabilir")]
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Şehir zorunludur")]
        [StringLength(100, ErrorMessage = "Şehir en fazla 100 karakter olabilir")]
        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email zorunludur.")]
        [StringLength(100, ErrorMessage = "Email en fazla 100 karakter olabilir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;


        [Required(ErrorMessage = "İlçe zorunludur")]
        [StringLength(100, ErrorMessage = "İlçe en fazla 100 karakter olabilir")]
        [JsonPropertyName("district")]
        public string District { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Mahalle adresi zorunludur")]
        [StringLength(250, ErrorMessage = "Mahalle adresi en fazla 250 karakter olabilir")]
        [JsonPropertyName("Neighborhood")]
        public string Neighborhood { get; set; } = string.Empty;
        
        [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir")]
        [JsonPropertyName("zipCode")]
        public string? ZipCode { get; set; }
        
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [StringLength(15, ErrorMessage = "Telefon numarası en fazla 15 karakter olabilir")]
        [JsonPropertyName("phoneNumber")]
        public string? PhoneNumber { get; set; }
        
        [Required(ErrorMessage = "Alıcı adı zorunludur")]
        [StringLength(100, ErrorMessage = "Alıcı adı en fazla 100 karakter olabilir")]
        [JsonPropertyName("receiverName")]
        public string ReceiverName { get; set; } = string.Empty;
        
        [JsonPropertyName("isDefault")]
        public bool IsDefault { get; set; }
        
        [JsonPropertyName("userId")]
        public string? UserId { get; set; }
        
        // JavaScript ile uyumlu özellikler
        [JsonPropertyName("recipientName")]
        public string RecipientName { get; set; } = string.Empty;
        [JsonPropertyName("fullAddress")]
        public string FullAddress { get; set; } = string.Empty;
        [JsonPropertyName("postalCode")]
        public string PostalCode { get; set; } = string.Empty;
    }
}
