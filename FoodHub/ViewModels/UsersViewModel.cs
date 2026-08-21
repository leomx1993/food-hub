namespace FoodHub.ViewModels
{
    public class UsersViewModel
    {
        public class GetUserReturn
        {
            public long Id { get; set; } 
            public string Name { get; set; }
            public string Email { get; set; }

            public Role Role { get; set; }
        }
        public enum Role
        {
            Admin,
            Common,
        }
    }
}
