namespace ViceTracker.Models
{
    public class RelapseRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserViceId { get; set; }
        public UserVice UserVice { get; set; }
        public DateTime MomentOfRelapse { get; set; }
        public TimeSpan AbstinenceTime { get; set; }
        public string Motive { get; set; }


        public RelapseRecord(UserVice userVice, string _motive)
        {
            this.UserVice = userVice;
            UserViceId = userVice.Id;
            Motive = _motive;
            MomentOfRelapse = DateTime.Now;
            AbstinenceTime = DateTime.Now - userVice.TrackingStart;
        }
    }
}
