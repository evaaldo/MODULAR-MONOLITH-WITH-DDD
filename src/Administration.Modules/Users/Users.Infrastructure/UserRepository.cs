using System.Data;
using Dapper;
using Users.Application;
using Users.Domain;

namespace Users.Infrastructure;

public class UserRepository : IUserRepository
{
    private readonly IDbConnection _db;

    public UserRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<IEnumerable<User?>> GetAllUsersAsync()
    {
        var sql = """
                        SELECT Id, Name, Email
                        FROM Users;
                    """;

        var data = await _db.QueryAsync<UserData>(sql);

        return data.Select(x => new User(Guid.Parse(x.Id), x.Name, x.Email));
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        var sql = """
                    SELECT  Id, Name, Email
                    FROM Users
                    WHERE Id = @Id;
                  """;
        
        var data = await _db.QuerySingleOrDefaultAsync<UserData>(sql, new { Id = id.ToString() });
        
        if (data == null) return null;

        return new User(Guid.Parse(data.Id), data.Name, data.Email);
    }

    public async Task CreateUserAsync(User user)
    {
        var sql = """
                    INSERT INTO Users (Id, Name, Email)
                    VALUES (@Id, @Name, @Email);
                  """;
        
        await _db.ExecuteAsync(sql, new { Id = user.Id.ToString(), Name = user.Name, Email = user.Email });
    }

    public async Task UpdateUserByIdAsync(Guid id, User user)
    {
        var sql = """
                    UPDATE Users
                    SET Name = @Name, Email = @Email
                    WHERE Id = @Id;
                  """;

        await _db.ExecuteAsync(sql, new { Id = id.ToString(), Name = user.Name, Email = user.Email });
    }

    public async Task DeleteUserByIdAsync(Guid id)
    {
        string sql = """
                        DELETE FROM Users
                        WHERE Id = @Id;
                     """;
        
        await _db.ExecuteAsync(sql, new { Id = id.ToString() });
    }
}