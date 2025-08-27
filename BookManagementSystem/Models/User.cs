namespace BookManagementSystem.Models
{
    public partial class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string? Role { get; set; }

        public bool? IsDeleted { get; set; }

        public virtual ICollection<ActivityLog> ActivityLogs { get; set; }= new List<ActivityLog>();

        public virtual ICollection<Order> Orders { get; set;} = new List<Order>();

        public virtual ICollection<ShoppingCart> ShoppingCarts { get; set; } = new List<ShoppingCart>();
    }
}
