namespace UsersBlazorApp.Models;

/// <summary>
/// DTO pour représenter un utilisateur dans les réponses API
/// </summary>
public class UserDto
{
    /// <summary>
    /// Identifiant unique de l'utilisateur
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nom de l'utilisateur
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email de l'utilisateur
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Rôle de l'utilisateur
    /// </summary>
    public string Role { get; set; } = "User";

    /// <summary>
    /// Date de création de l'utilisateur
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Dernière connexion de l'utilisateur
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Indique si le compte est actif
    /// </summary>
    public bool IsActive { get; set; }
}
