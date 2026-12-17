using Models;
using MyProject.Data;

namespace Services;

public class AuthService(AppDbContext dbContext)
{
    public async Task RegisterUser(User user)
    {
        await dbContext.Users.AddAsync(user);
    }

    public async Task LoginUser()
    {
        
    }
}