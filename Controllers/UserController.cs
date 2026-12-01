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
}
