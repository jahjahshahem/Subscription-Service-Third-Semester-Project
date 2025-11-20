using System.ComponentModel.DataAnnotations;

namespace API.DTOs.Configuration;

/// <summary>
/// Represents configuration options for connecting to a PostgreSQL database.
/// </summary>
public class PostgresOptions {
    [Required]
    public string Host { get; set; } = default!;
    [Range(1, 65535)]
    public int Port { get; set; }
    [Required]
    public string Database { get; set; } = default!;
    [Required]
    public string User { get; set; } = default!;
    [Required]
    public string Password { get; set; } = default!;

    public string ConnectionString =>
        $"Host={Host};Port={Port};Database={Database};Username={User};Password={Password}";
}