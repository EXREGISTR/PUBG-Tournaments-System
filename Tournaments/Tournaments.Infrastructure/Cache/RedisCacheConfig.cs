using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Cache;

internal class RedisCacheConfig {
    [Range(1, 24)] 
    [Required]
    public int StageDataLifetimeInHours { get; set; } = 3;
}