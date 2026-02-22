namespace EmailNightProject.Dtos
{
    public class CreateMessageDto
    {
        public string SenderEmail { get; set; }
        public string ReceiverEmail { get; set; }
        public string Subject { get; set; }
        public string MessageDetail { get; set; }
        public DateTime SendingDate { get; set; }
        public int CategoryId { get; set; }
    }
}
