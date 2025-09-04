using System;
using System.ComponentModel.DataAnnotations;

namespace API.DTO;

public class RegisterDto
{
    [Required] //Data Annotation
    public string name { get; set; }
    [Required]
    [EmailAddress]
    public string email { get; set; }
    [Required]
    [MinLength(6)]
    public string password { get; set; }
}
