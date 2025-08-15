using System;

namespace API.Entity;

public class AppUser
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string name { get; set; }
    public required string email { get; set; }
}
