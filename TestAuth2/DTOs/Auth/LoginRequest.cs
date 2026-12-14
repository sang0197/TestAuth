using System.ComponentModel.DataAnnotations;

namespace TestAuth2.DTOs.Auth
{
    /// <summary>
    /// Login request dto
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Username
        /// </summary>
        /// <example>username</example>
        [Required]
        public string Login { get; set; } = string.Empty;

        /// <summary>
        /// Password
        /// </summary>
        /// <example>123456Aa@</example>
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
