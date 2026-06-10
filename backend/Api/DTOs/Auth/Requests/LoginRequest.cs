using System.ComponentModel.DataAnnotations;

namespace Api.DTOs.Auth.Requests;

/* POST /api/auth/login request body */
public record LoginRequest(
    [Required(ErrorMessage = "Please enter your username.")]
    string Username,
    [Required(ErrorMessage = "Please enter your password.")]
    string Password);
