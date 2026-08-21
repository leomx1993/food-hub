using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        [HttpGet(Name = "Users")]
        public async Task<ActionResult<UsersViewModel.GetUserReturn>> GetMockedUsers()
        {
            var users = new List<UsersViewModel.GetUserReturn>()
            {
                new()
                {
                    Id = 1,
                    Name = "Leonardo",
                    Email = "leo@example.com",
                    Role = UsersViewModel.Role.Admin
                },
                new()
                {
                    Id = 2,
                    Name = "John",
                    Email = "john@example.com",
                    Role = UsersViewModel.Role.Common
                }
            };
            return Ok(users);
        }

    }
}
