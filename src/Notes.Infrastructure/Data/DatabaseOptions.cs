using System.ComponentModel.DataAnnotations;

namespace Notes.Infrastructure.Data
{
    public class DatabaseOptions
    {
        public const string SectionName = "Database";

        public bool AutoMigrate {  get; set; }

        [Range(0, 50)]
        public int RetryCount { get; set; } = 10;

        [Range(1, 60)]
        public int RetryDelaySeconds { get; set; } = 2;
    }
}
