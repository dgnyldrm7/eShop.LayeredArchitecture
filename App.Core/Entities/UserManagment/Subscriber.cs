namespace App.Core.Entities.UserManagment
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public DateTime SubscribedOn { get; set; }
        public bool IsActive { get; set; }
    }
}