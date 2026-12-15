namespace TradePractice
{
    internal enum Role
    {
        Guest,
        Customer,
        Manager,
        Administrator
    }

    internal sealed class Session
    {
        public Role Role { get; set; }
        public string FullName { get; set; }

        public Session(Role role, string fullName)
        {
            Role = role;
            FullName = fullName;
        }

        public bool CanBrowseOrders => Role is Role.Manager or Role.Administrator;
        public bool CanManage => Role is Role.Administrator;
    }
}
