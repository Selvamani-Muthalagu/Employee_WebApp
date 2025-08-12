using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement_API.Data;
using EmployeeManagement_API.Entity;
using EmployeeManagement_API.Models;

namespace EmployeeManagement_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {
        public readonly EmployeeMgtContext _dbcontext;

        public EmployeeController(EmployeeMgtContext dbContext)
        {
            _dbcontext = dbContext;
        }


        [HttpGet]
        public IActionResult EmployeeDetails()
        {
            try
            {
                var employees = _dbcontext.Employees.ToList();

                if (employees == null || !employees.Any())
                {
                    return NotFound(new { message = "No employees found." });
                }

                return Ok(new { data = employees });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpPost("create")]
        public IActionResult Create(Employee employee)
        {
            if (_dbcontext.Employees.Any(e => e.Email == employee.Email))
            {
                return BadRequest(new { message = "Email already exists." });
            }

            if (ModelState.IsValid)
            {
                _dbcontext.Employees.Add(employee);
                _dbcontext.SaveChanges();
                return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.EmployeeId }, employee);
            }
            return BadRequest(new { message = "Invalid employee data.", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound(new { message = "Employee not found." });
            }

            return Ok(employee);
        }

        [HttpPut("edit/{id}")]
        public IActionResult Edit(int id, EmployeeModel employee)
        {
            var existingEmployee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == id);

            if (existingEmployee == null)
            {
                return NotFound(new { message = "Employee not found." });
            }
            if (id != employee.EmployeeId)
            {
                return BadRequest(new { message = "Employee ID mismatch." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Invalid data.", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }


            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.Department = employee.Department;
            existingEmployee.Designation = employee.Designation;

            _dbcontext.SaveChanges();
            return Ok(existingEmployee);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var employee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound(new { message = "Employee not found." });
            }

            _dbcontext.Employees.Remove(employee);
            _dbcontext.SaveChanges();

            return NoContent(); 
        }

        [HttpGet("assigncredentials/{employeeId}")]
        public IActionResult AssignToCredentials(int employeeId)
        {
            var login = _dbcontext.Userlogins.FirstOrDefault(u => u.EmployeeId == employeeId);

            if (login == null)
            {
                return NotFound(new { message = "Login credentials not found for this employee." });
            }

            // Return login credentials along with available roles
            var response = new
            {
                login = login,
                roles = new List<object>
            {
                new { Text = "Admin", Value = 1 },
                new { Text = "Employee", Value = 2 }
            }
            };

            return Ok(response);
        }

        [HttpPost("assigncredentials")]
        public IActionResult AssignToCredentials(Userlogin updatedLogin)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Invalid data.", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
            }

            var login = _dbcontext.Userlogins.FirstOrDefault(u => u.UserId == updatedLogin.UserId);

            if (login == null)
            {
                return NotFound(new { message = "Login record not found." });
            }

            // Update the login details
            login.UserName = updatedLogin.UserName;
            login.Email = updatedLogin.Email;
            login.Password = updatedLogin.Password;
            login.Role = updatedLogin.Role;
            login.RoleName = updatedLogin.RoleName;

            // Save the changes to the database
            _dbcontext.SaveChanges();

            // Return the updated login details
            return Ok(new { message = "Login credentials updated successfully.", login = login });
        }


            // GET api/employee/profiles
            [HttpGet("profiles")]
            public IActionResult Profiles()
            {
                // Retrieve the UserId from the session
                int? userId = HttpContext.Session.GetInt32("UserId");

                // Check if the user is logged in
                if (userId == null)
                {
                    return Unauthorized(new { message = "User not logged in. Please log in first." });
                }

                // Retrieve the user's login data
                var user = _dbcontext.Userlogins.FirstOrDefault(u => u.UserId == userId);
                if (user == null || user.EmployeeId == null)
                {
                    return Unauthorized(new { message = "User not found or employee profile not linked." });
                }

                // Retrieve the employee details using EmployeeId
                var employee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == user.EmployeeId);
                if (employee == null)
                {
                    return NotFound(new { message = "Employee profile not found." });
                }

                // Return the employee profile as JSON
                return Ok(employee);
            }
        


    }
}












