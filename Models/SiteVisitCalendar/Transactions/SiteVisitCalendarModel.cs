using System;
using System.ComponentModel;

namespace ETIIOnlineInquiry.Models.SiteVisitCalendar.Transactions
{
    public class SiteVisitCalendarModel
    {
        public long Id { get; set; } = 0;

        [DisplayName("Preferred Time")]
        public int PreferredTimeId { get; set; }

        [DisplayName("Preferred Project")]
        public string ProjectCode { get; set; }

        [DisplayName("Full Name")]
        public string FullName { get; set; }

        [DisplayName("Contact Number")]
        public string ContactNumber { get; set; }

        public DateTime DateScheduled { get; set; } = DateTime.Now;

        [DisplayName("Email Address")]
        public string EmailAddress { get; set; } = string.Empty;

        public bool IsAgree { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [DisplayName("Preferred Time Text")]
        public string PreferredTimeText { get; set; }

    }
}