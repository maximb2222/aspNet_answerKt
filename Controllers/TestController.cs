using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace aspNet_answerKt.Controllers
{
    public class TestController : Controller
    {
        public async Task Text()
        {
            Response.ContentType = "text/plain";
            await Response.WriteAsync("Hello, world!");
        }

        public async Task Html()
        {
            Response.ContentType = "text/html";
            await Response.WriteAsync("<!DOCTYPE html><html><head><title>Test Page</title></head><body><h1>Welcome</h1><p>This is a test HTML page</p></body></html>");
        }

        public IActionResult Json()
        {
            var data = new { Name = "John Doe", Age = 30 };
            return Json(data);
        }

        public async Task File()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "test.txt");
            Response.ContentType = "text/plain";
            await Response.SendFileAsync(filePath);
        }

        public async Task Status()
        {
            Response.StatusCode = 404;
            Response.ContentType = "text/plain";
            await Response.WriteAsync("Error 404 - Not Found");
        }

        public async Task Cookie()
        {
            Response.Cookies.Append("user", "Answer", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddMinutes(10),
                HttpOnly = true,
                Secure = true
            });

            Response.ContentType = "text/plain";
            await Response.WriteAsync("Cookie 'user' with value 'Answer' has been set");
        }
    }
}