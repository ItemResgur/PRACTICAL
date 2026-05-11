using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using SimpleWebAPI.Models;

namespace SimpleWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // In-memory storage for users and tokens
        public static readonly Dictionary<string, string> Users = new Dictionary<string, string>(); // Username -> Password
        public static readonly Dictionary<string, string> Tokens = new Dictionary<string, string>(); // Token -> Username

        [HttpPost("register")]
        public ActionResult Register([FromBody] UserCredentials creds)
        {
            if (string.IsNullOrWhiteSpace(creds.Username) || string.IsNullOrWhiteSpace(creds.Password))
            {
                return BadRequest("Имя пользователя и пароль не могут быть пустыми.");
            }

            if (Users.ContainsKey(creds.Username))
            {
                return Conflict("Пользователь с таким именем уже существует.");
            }

            Users[creds.Username] = creds.Password;
            return Ok(new { message = "Регистрация успешна" });
        }

        [HttpPost("login")]
        public ActionResult<TokenResponse> Login([FromBody] UserCredentials creds)
        {
            if (Users.TryGetValue(creds.Username, out var password) && password == creds.Password)
            {
                // Generate a simple token
                var token = Guid.NewGuid().ToString();
                Tokens[token] = creds.Username;
                
                return Ok(new TokenResponse { Token = token });
            }

            return Unauthorized("Неверное имя пользователя или пароль.");
        }
    }
}