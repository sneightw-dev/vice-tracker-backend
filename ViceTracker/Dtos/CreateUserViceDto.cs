using ViceTracker.Models;

namespace ViceTracker.Dtos
{
    public class CreateUserViceDto
    {
        public Vices Type { get; set; }
        public DateTime? StartedAt { get; set; }
        public string OtherName { get; set; } = string.Empty;
    }
}
