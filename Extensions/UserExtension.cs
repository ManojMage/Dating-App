using System;
using API.DTO;
using API.Entity;
using API.Interfaces;

namespace API.Extensions;

//We cannot use dependency injection in static class,It cannot be instanciated
public static class AppUserExtension //Extension methos - allow us to extend the functionlialy of the class(reuse the code)
{
    public static UserDto ToDto(this AppUser user, ITokenService tokenService)//the first parameter should be the think that we are extending, reference it using this keyword
    {
        return new UserDto
        {
            Name = user.name,
            Email = user.email,
            Token = tokenService.CreateToken(user)
        };
    }
}
