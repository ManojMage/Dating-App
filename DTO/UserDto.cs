using System;

namespace API.DTO;

public class UserDto
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? ImageUrl { get; set; }
    public required string Token { get; set; }
}
