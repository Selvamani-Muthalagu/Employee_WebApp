using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement_API.Data;
using EmployeeManagement_API.Entity;
using EmployeeManagement_API.Models;

namespace EmployeeManagement_API.Controllers
{
    public class LoginController : Controller
    {
        public readonly EmployeeMgtContext _dbcontext;

        public LoginController(EmployeeMgtContext dbContext)
        {
            _dbcontext = dbContext;
        }


        [HttpPost]
        [Route("Login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _dbcontext.Userlogins.FirstOrDefault(u => u.UserName == model.Username);

                if (user != null && user.Password == model.Password)
                {
                    var userResponse = new
                    {
                        UserName = user.UserName,
                        Role = user.Role,
                        UserId = user.UserId
                    };

                    if (user.Role == 1)
                    {
                        return Ok(new { message = "Admin login successful", redirectUrl = "/Employee/EmployeeDetails" });
                    }
                    else if (user.Role == 2)
                    {
                        return Ok(new { message = "Employee login successful", redirectUrl = "/Employee/Profiles" });
                    }

                    return Ok(new { message = "Login successful" });
                }

                return Unauthorized(new { message = "Invalid login credentials." });
            }

            return BadRequest(new { message = "Invalid input." });
        }

        //[HttpPost("logout")]
        //public IActionResult Logout()
        //{
        //    HttpContext.Session.Clear();
        //    return Ok(new { message = "Logged out successfully" });
        //}


        //[HttpPost("forgot-password")]
        //public IActionResult ForgotPassword([FromBody] ForgotPasswordModel model)
        //{
        //    if (string.IsNullOrEmpty(model.Email))
        //    {
        //        return BadRequest(new { message = "Email is required." });
        //    }

        //    var user = _dbcontext.Userlogins.FirstOrDefault(u => u.Email == model.Email);

        //    if (user == null)
        //    {
        //        return NotFound(new { message = "User not found." });
        //    }

        //    // Here, generate a password reset token, or send an email with reset instructions.
        //    // Example: You could call a service that sends an email.
        //    // SendPasswordResetEmail(user);

        //    return Ok(new { message = "Password reset email sent." });
        //}
    }
}
