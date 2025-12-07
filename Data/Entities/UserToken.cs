namespace BookApi.Data.Entities
{
    public class UserToken
    {
        public Guid ID { get; set; }
        public Guid User_ID { get; set; }
        public string Refresh_Token { get; set; } = "";
        public string IP_Address { get; set; } = "";
        public bool Active { get; set; } = true;
        public string Device { get; set; } = "";
        public DateTime Login_Date { get; set; } = DateTime.Now;
        public DateTime Expire_Date { get; set; } = DateTime.Now;

    }
}
