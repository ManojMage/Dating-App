using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace API.Entity;

public class AppUser //Entity class define structure of the database table
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string name { get; set; }
    public required string email { get; set; }
    //Hasing - One-way function that takes input(like a password) and convert it into fixed-size hash(array of bytes).
    //Salting - Adding a random value(sequence of bytes) to the password befor hashing.
    //while login , we already store this salt so we add the salt like password + salt and hash it
    //then compare it in db whether the password is matching.
    public required byte[] passwordHash { get; set; }
    public required byte[] passwordSalt { get; set; }


   
}
