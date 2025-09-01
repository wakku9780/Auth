namespace SecureAuthAPI.Models.Auth
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public int ExpiresIn { get; set; }
        public UserResponse User { get; set; }
    }

    public class UserResponse
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
