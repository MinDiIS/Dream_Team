using System.ComponentModel.DataAnnotations;

namespace CoffeeRoast.Models
{
    
    public class LoginModel
    {
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль обязателен")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; } // В реальном проекте храните только хэш!
    
        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }
    }

   
}