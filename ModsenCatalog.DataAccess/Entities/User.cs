namespace ModsenCatalog.DataAccess.Entities
{
    public class User : ISoftDeletable
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
