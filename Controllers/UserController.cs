using DotnetAPI.Data;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly DataContextDapper _dapper;
    private readonly ILogger<UserController> _logger;

    public UserController(IConfiguration configuration, ILogger<UserController> logger)
    {
        _dapper = new DataContextDapper(configuration);
        _logger = logger;
    }

    [HttpGet("TestConnection")]
    public DateTime TestConnection()
    {
        return _dapper.LoadDataSingle<DateTime>("SELECT GETDATE()");
    }

    [HttpGet("GetUsers")]
    public IActionResult GetUsers()
    {
        string sql = @"
            SELECT  [UserId],
                    [FirstName],
                    [LastName],
                    [Email],
                    [Gender],
                    [Active] FROM TutorialAppSchema.Users
        ";
        IEnumerable<User> users = _dapper.LoadData<User>(sql);
        if (!users.Any()) return NoContent();
        return Ok(users);
    }

    [HttpGet("GetSingleUser/{userId}")]
    public IActionResult GetSingleUser(int userId)
    {
        string sql = @"
            SELECT  [UserId],
                    [FirstName],
                    [LastName],
                    [Email],
                    [Gender],
                    [Active]
            FROM TutorialAppSchema.Users
            WHERE [UserId] = @userId";

        User? user = _dapper.LoadDataSingle<User?>(sql, new { userId });
        if (user == null) return NotFound();
        return Ok(user);
    }

    [HttpPost("AddUser")]
    public IActionResult AddUser(User user)
    {
        string sql = @"
            INSERT INTO TutorialAppSchema.Users
                ([FirstName], [LastName], [Email], [Gender], [Active])
            VALUES
                (@FirstName, @LastName, @Email, @Gender, @Active)";

        if (_dapper.ExecuteQuery(sql, user))
            return CreatedAtAction(nameof(GetSingleUser), new { userId = user.UserId }, user);

        return StatusCode(500, "Failed to add user.");
    }

    [HttpPut("UpdateUser")]
    public IActionResult UpdateUser(User user)
    {
        string sql = @"
            UPDATE TutorialAppSchema.Users
            SET     [FirstName] = @FirstName,
                    [LastName]  = @LastName,
                    [Email]     = @Email,
                    [Gender]    = @Gender,
                    [Active]    = @Active
            WHERE   [UserId] = @UserId";

        int rowsAffected = _dapper.ExecuteSqlWithRowCount(sql, user);

        if (rowsAffected == 0) return NotFound();
        if (rowsAffected > 0) return Ok();

        return StatusCode(500, "Failed to update user.");
    }

    [HttpDelete("DeleteUser/{userId}")]
    public IActionResult DeleteUser(int userId)
    {
        User? existing = _dapper.LoadDataSingle<User?>(
            "SELECT [UserId] FROM TutorialAppSchema.Users WHERE [UserId] = @userId",
            new { userId });

        if (existing == null) return NotFound();

        string sql = @"
            DELETE FROM TutorialAppSchema.Users
            WHERE [UserId] = @userId";

        if (_dapper.ExecuteQuery(sql, new { userId }))
            return Ok();

        return StatusCode(500, "Failed to delete user.");
    }
}
