using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Authentication;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Policy = "AdminOnly")]
    public class UsersController : ControllerBase
    {
        private readonly IPasswordHashingService _hashingService;

        public UsersController(IPasswordHashingService hashingService)
        {
            _hashingService = hashingService;
        }

        /// <summary>
        /// GET /api/users
        /// Returns all registered users.
        /// Restricted to Admins — only an admin should be able to list all accounts.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserModel>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public IActionResult GetAllUsers()
        {
            var users = UserDataAccess.GetUsers();
            return Ok(users);
        }

        /// <summary>
        /// GET /api/users/admin
        /// Returns only users whose Role is 'Admin'.
        /// Restricted to Admins.
        /// </summary>
        [HttpGet("admin")]
        [ProducesResponseType(typeof(IEnumerable<UserModel>), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        public IActionResult GetAdminUsersOnly()
        {
            var admins = UserDataAccess.GetAdminUsers();
            return Ok(admins);
        }

        /// <summary>
        /// GET /api/users/{id}
        /// Returns a single user by ID.
        /// Both Admins and regular Users may fetch a user profile.
        /// </summary>
        [HttpGet("{id}", Name = "GetUser")]
        [Authorize(Policy = "UserOnly")]
        [ProducesResponseType(typeof(UserModel), 200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public IActionResult GetUserById(int id)
        {
            var user = UserDataAccess.GetUserById(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        /// <summary>
        /// POST /api/users
        /// Registers a new user. The plain-text password in the request body is
        /// hashed by the registered IPasswordHashingService before being persisted —
        /// the raw password is never stored.
        ///
        /// This endpoint is [AllowAnonymous] so unauthenticated clients can self-register.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(UserModel), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public IActionResult AddUser(UserModel newUser)
        {
            if (newUser is null) return BadRequest("User data is required.");

            if (string.IsNullOrWhiteSpace(newUser.Email)       ||
                string.IsNullOrWhiteSpace(newUser.FirstName)   ||
                string.IsNullOrWhiteSpace(newUser.LastName)    ||
                string.IsNullOrWhiteSpace(newUser.PasswordHash))
                return BadRequest("Email, FirstName, LastName, and PasswordHash (plain-text password) are required.");

            if (UserDataAccess.EmailExists(newUser.Email))
                return Conflict($"A user with email '{newUser.Email}' already exists.");

            // Hash the plain-text password before persisting.
            // The caller sends their plain password in the PasswordHash field during registration.
            // The registered IPasswordHashingService determines which algorithm is used
            // (PBKDF2 or BCrypt — configured in Program.cs).
            newUser.PasswordHash = _hashingService.Hash(newUser.PasswordHash);
            newUser.CreatedDate  = DateTime.Now;
            newUser.ModifiedDate = DateTime.Now;

            var created = UserDataAccess.AddUser(newUser);
            return CreatedAtRoute("GetUser", new { id = created!.Id }, created);
        }

        /// <summary>
        /// PUT /api/users/{id}
        /// Updates non-sensitive user profile fields: FirstName, LastName, Description, Role.
        /// Email and Password changes are handled by the PATCH endpoint.
        /// Restricted to Admins.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public IActionResult UpdateUser(int id, UserModel updatedUser)
        {
            if (updatedUser is null) return BadRequest("User data is required.");

            var success = UserDataAccess.UpdateUser(id, updatedUser);
            if (!success) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// DELETE /api/users/{id}
        /// Permanently removes a user record.
        /// Restricted to Admins only.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public IActionResult DeleteUser(int id)
        {
            var success = UserDataAccess.DeleteUser(id);
            if (!success) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// PATCH /api/users/{id}
        /// Updates a user's email and password only.
        /// The new plain-text password from the LoginModel body is hashed before storing.
        /// Restricted to Admins.
        /// </summary>
        [HttpPatch("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public IActionResult PatchUser(int id, LoginModel loginModel)
        {
            if (loginModel is null) return BadRequest("Login data is required.");

            if (string.IsNullOrWhiteSpace(loginModel.Email) ||
                string.IsNullOrWhiteSpace(loginModel.Password))
                return BadRequest("Both Email and Password are required.");

            var existingUser = UserDataAccess.GetUserById(id);
            if (existingUser is null) return NotFound();

            // Check the new email is not already taken by a different account.
            if (!existingUser.Email.Equals(loginModel.Email, StringComparison.OrdinalIgnoreCase) &&
                UserDataAccess.EmailExists(loginModel.Email))
                return Conflict($"Email '{loginModel.Email}' is already in use.");

            // Hash the new password before storing.
            var newHash = _hashingService.Hash(loginModel.Password);

            var success = UserDataAccess.PatchUser(id, loginModel.Email, newHash);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
