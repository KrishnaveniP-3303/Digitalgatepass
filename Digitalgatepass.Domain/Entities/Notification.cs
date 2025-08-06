namespace Digitalgatepass.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public int ReceiverUserId { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; } = false;
    }
}
