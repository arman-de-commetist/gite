using Microsoft.AspNetCore.SignalR;

namespace WebApplication1.Servises
{
    public interface IUserService
    {
        Task<User> UpdateUser(User user);
        Task<List<User>> CreateUser(User user);
    }
    public class UserService : IUserService
    {
        List<User> _users = new List<User>
{
    new()
    {
        Id = 1,
        Name = "John Doe",
        Email = "john.doe@gmail.com",
        Password = "123456"
    },
    new()
    {
        Id = 2,
        Name = "Jane Smith",
        Email = "jane.smith@gmail.com",
        Password = "qwerty"
    },
    new()
    {
        Id = 3,
        Name = "Michael Johnson",
        Email = "michael.johnson@gmail.com",
        Password = "password123"
    },
    new()
    {
        Id = 4,
        Name = "Emily Davis",
        Email = "emily.davis@gmail.com",
        Password = "emily2024"
    },
    new()
    {
        Id = 5,
        Name = "Chris Brown",
        Email = "chris.brown@gmail.com",
        Password = "securepass"
    }
};

        public Task<List<User>> CreateUser(User user)
        {
            //Реализовать метод
            throw new NotImplementedException();
        }
        public async Task<User> UpdateUser(User userReq)
        {
            var user = _users.FirstOrDefault(x => x.Id == userReq.Id);
            if(userReq.Name != null) 
                user.Name = userReq.Name;
            
            if(userReq.Email != null) 
                user.Email = userReq.Email;
           
            if (userReq.Password != null) 
                user.Password = userReq.Password;
           
            return user;
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}