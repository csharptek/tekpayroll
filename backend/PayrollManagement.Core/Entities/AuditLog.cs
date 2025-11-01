using System.ComponentModel.DataAnnotations;

namespace PayrollManagement.Core.Entities;

/// <summary>
/// Represents audit log for tracking system changes
/// </summary>
public class AuditLog
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string EntityName { get; set; } = string.Empty;
    
    public int EntityId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty; // CREATE, UPDATE, DELETE
    
    [MaxLength(2000)]
    public string? OldValues { get; set; }
    
    [MaxLength(2000)]
    public string? NewValues { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string UserId { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string? UserName { get; set; }
    
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    [MaxLength(45)]
    public string? IpAddress { get; set; }
    
    [MaxLength(500)]
    public string? UserAgent { get; set; }
}
