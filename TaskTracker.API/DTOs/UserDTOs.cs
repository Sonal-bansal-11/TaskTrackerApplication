namespace TaskTracker.API.DTOs
{
    // What we send to Angular (Notice we never send the PasswordHash!)
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string RoleName { get; set; } = null!; // Flattened from the Role table
    }
}