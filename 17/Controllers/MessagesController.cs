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
        public ActionResult Post([FromBody] Message message)
        {
            // Ensure the message has an ID.
            if (message.Id == Guid.Empty)
            {
                message.Id = Guid.NewGuid();
            }

            // Always set Timestamp to the server's time of receipt.
            message.Timestamp = DateTime.UtcNow;

            messages.Add(message);
            return Ok();
        }
    }
}
