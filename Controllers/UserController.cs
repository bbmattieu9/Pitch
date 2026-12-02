using DotnetAPI.Data;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private DataContextDapper _dapper;

    public UserController(IConfiguration configuration)
    {
        _dapper = new DataContextDapper(configuration);
    }

    [HttpGet("TestConnection")]
    public DateTime TestConnection()
    {
        return _dapper.LoadDataSingle<DateTime>("SELECT GETDATE()");
    }

    [HttpGet("GetUsers")]
    public IEnumerable<User> GetUsers()
    {
        string sql = @"
            SELECT  [UserId],
                    [FirstName],
                    [LastName],
                    [Email],
                    [Gender],
                    [Active] FROM TutorialAppSchema.Users
        ";
        return _dapper.LoadData<User>(sql);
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

        if (_dapper.ExecuteQuery(sql, user))
            return Ok();

        return StatusCode(500, "Failed to update user.");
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
            return Ok();

        return StatusCode(500, "Failed to add user.");
    }

    [HttpDelete("DeleteUser/{userId}")]
    public IActionResult DeleteUser(int userId)
    {
        string sql = @"
            DELETE FROM TutorialAppSchema.Users
            WHERE [UserId] = @userId";

        if (_dapper.ExecuteQuery(sql, new { userId }))
            return Ok();

        return StatusCode(500, "Failed to delete user.");
    }
}
