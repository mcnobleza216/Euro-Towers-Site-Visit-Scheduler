using System;

namespace ETIIOnlineInquiry.Models.SiteVisitCalendar.References
{
    public class PreferredTimeModel
    {
        public int Id { get; set; }
        public string TimeDesc { get; set; }
        public string Status { get; set; }
        public int SortOrder { get; set; }
        public DateTime DateCreated { get; set; }
    }
}