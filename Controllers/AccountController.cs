using System.Security.Cryptography;
using System.Text;
using API.Data;
using API.Entity;
using Microsoft.AspNetCore.Mvc;
using API.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using API.Interfaces;
using API.Extensions;

namespace API.Controllers;

//We need to inject the Interface of token service not the implementation class,
public class AccountController(AppDbContext context,ITokenService tokenService) : BaseApiController
{
    [HttpPost("Register")] //api/Account/Register
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        if (await IsEmailAlreadyExist(registerDto.email)) return BadRequest("Email already exist");
        using var hmac = new HMACSHA512(); //using statement ensures that the object is disposed automatically when execution leaves the using scope(when the method register finishes execution) - even if the exception thrown

        var user = new AppUser
        {
            name = registerDto.name,
            email = registerDto.email,
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.password)),
            passwordSalt = hmac.Key
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user.ToDto(tokenService); //Used Extension method to extend the user functionality
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
    {
        var user = await context.Users.SingleOrDefaultAsync(x => x.email == loginDto.email);
        if (user == null) return Unauthorized("Invalid email");

        using var hmac = new HMACSHA512(user.passwordSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.password));

        for (var i = 0; i < computedHash.Length; i++)
        {
            if (computedHash[i] != user.passwordHash[i])
            {
                return Unauthorized("Invalid password");
            }
        }

      return user.ToDto(tokenService);

    }

    public async Task<bool> IsEmailAlreadyExist(string email)
    {
        return await context.Users.AnyAsync(x => x.email.ToLower() == email.ToLower());
    }
}
