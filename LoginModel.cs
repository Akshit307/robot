namespace robot_controller_api
{
    /// <summary>
    /// Value object used to carry login credentials from the HTTP client.
    /// Not persisted — maps directly onto the Authorization header payload.
    /// </summary>
    public class LoginModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
