namespace TicTacToe.Domain.Entities;

public class User
{
    public int Id { get; set; }                       // User ki unique pehchaan
    public string Username { get; set; } = "";        // Login ka naam
    public string PasswordHash { get; set; } = "";    // Password (chhupa hua/hashed, seedha nahi)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Account kab bana
}