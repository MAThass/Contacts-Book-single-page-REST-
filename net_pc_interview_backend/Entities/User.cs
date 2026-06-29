namespace net_pc_interview_backend.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateTime Created { get; set; } =  DateTime.UtcNow;
}