using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace ViceTracker.Models
{
    public class UserVice
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; }
        public Vices Type { get; set; }
        public DateTime TrackingStart { get; set; }
        public List<RelapseRecord> relapses { get; set; }
        public string Name { get; set; }
        public int LostCount { get { return relapses?.Count ?? 0; } }

        public UserVice(string _UserId, Vices _type, DateTime? startedAt = null, string otherName = "")
        {
            Type = _type;
            UserId = _UserId;
            TrackingStart = (startedAt.HasValue) ? startedAt.Value : DateTime.Now;
            relapses = new List<RelapseRecord>();

            bool hasCustomName = !string.IsNullOrEmpty(otherName);
            Name = (hasCustomName) ? otherName : Type.ToString("g");
        }
    }
}
