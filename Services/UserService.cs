using IsTakip.Context;
using IsTakip.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IsTakip.Services;

internal class UserService
{
    private DbSet<User> _users; 
    private readonly IsTakipDbContext _context;

    public UserService()
    {
        _context = new IsTakipDbContext();
        _users = _context.Users; 
    }


    public async Task<User?> AddUser(User _user)
    {
        var existingUser = await _users.FirstOrDefaultAsync(u => u.UserName == _user.UserName);
        if (existingUser != null)
        {
            return existingUser;
        }

        var hasher = new PasswordHasher<User>();



        var newUser = new User
        {
            UserName = _user.UserName,
            PasswordHash = hasher.HashPassword(_user, _user.PasswordHash)
        };
        _users.Add(newUser);
        await _context.SaveChangesAsync();
        return newUser;

    } 

    public async Task<List<User>> GetAllUsers()
    {
        return await _users.ToListAsync();
    }   

}
