
namespace Organisation.IntegrationLayer
{
    internal class EmailSettings
    {
        public bool Enabled { get; set; } = false;
        public int Port { get; set; } = 587;
        public string Username { get; set; }
        public string Password { get; set; }
        public string FromAddress {  get; set; }
        public string FromName {  get; set; }
        public string Host { get; set; }
        public string Recipient { get; set; }
        public string Subject {  get; set; }
        public string Body { get; set; }
    }
}
