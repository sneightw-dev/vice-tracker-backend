using ViceTracker.Models;

namespace ViceTracker.Dtos
{
    public class RelapseDto
    {
        public Vices Type { get; set; }
        public string Motive { get; set; } = string.Empty;
    }
}
