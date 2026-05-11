using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using SimpleWebAPI.Models;

namespace SimpleWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        // Static list to store messages in memory
        private static List<Message> messages = new List<Message>();

        // GET: api/messages
        [HttpGet]
        public ActionResult<IEnumerable<Message>> Get()
        {
            return Ok(messages);
        }

        // POST: api/messages
        [HttpPost]
        public ActionResult Post([FromBody] TokenMessageDto dto)
        {
            // Validate token
            if (string.IsNullOrWhiteSpace(dto.Token) || !AuthController.Tokens.TryGetValue(dto.Token, out var username))
            {
                return Unauthorized("Недействительный или отсутствующий токен.");
            }

            // Create new message with username resolved from the token
            var message = new Message
            {
                Id = Guid.NewGuid(),
                Username = username, // The server adds the username!
                Text = dto.Message,
                Timestamp = DateTime.UtcNow
            };

            messages.Add(message);
            return Ok();
        }
    }
}