using System.ComponentModel;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentGenderModel
    {
        [DisplayName("Gender Id")]
        public string GenderId { get; set; }

        [DisplayName("Gender")]
        public string GenderName { get; set; }
    }
}