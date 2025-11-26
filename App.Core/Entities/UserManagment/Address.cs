using App.Core.Common.Entities;

namespace App.Core.Entities.UserManagment
{
    public class Address : EntityBase<int>
    {
        //Addres başlığı *
        public string? Title { get; set; }


        //il-Şehir *
        public string? City { get; set; }
        
        //İlçe *
        public string? District { get; set; }
        
        //Mahalle
        public string? Neighborhood { get; set; }


        //Genel Adres, detaylı olmalı!
        public string? FullAddress { get; set; }



        //Posta kodu
        public string? ZipCode { get; set; }
        
        //Telefon numarası
        public string? PhoneNumber { get; set; }
        

        //Kargoyu alacak kişi ismi soy ismi
        public string? ReceiverName { get; set; }

        //Email Adresi
        public string? EmailAddress { get; set; }


        public bool IsDefault { get; set; }


        public string UserId { get; set; } = default!;


        public AppUser? AppUser { get; set; }
    }
}