using CourseCatalog.DbFirst.Api.Data.Generated;
using CourseCatalog.DbFirst.Api.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CourseCatalog.DbFirst.Api.Data;

public sealed class UserRepository(CourseCatalogDbContext db)
{
    public async Task<bool> TryCreateAsync(
        RegisterRequest request,
        string passwordHash,
        CancellationToken cancellationToken)
    {
        var user = new User
        {
            Name = request.Name.Trim(),
            DateOfBirth = request.DateOfBirth!.Value,
            Designation = request.Designation,
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash
        };

        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            db.Entry(user).State = EntityState.Detached;
            return false;
        }
    }

    public Task<UserAccount?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return db.Users
            .AsNoTracking()
            .Where(user => user.Email == normalizedEmail)
            .Select(user => new UserAccount(
                user.Id,
                user.Name,
                user.Email,
                user.Designation,
                user.PasswordHash))
            .SingleOrDefaultAsync(cancellationToken);
    }
}