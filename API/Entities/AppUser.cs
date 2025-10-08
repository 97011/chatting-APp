using Microsoft.AspNetCore.Identity;

namespace API.Entities; //where this class is physical representation

public class AppUser : IdentityUser
{
    public required string DisplayName { get; set; }
    public string? ImageUrl { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    //Navigation Property
    public Member Member { get; set; } = null!;
}