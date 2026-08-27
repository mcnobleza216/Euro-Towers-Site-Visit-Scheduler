using System.ComponentModel;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentCivilStatusModel
    {

        [DisplayName("Civil Status Id")]
        public string CivilStatusId { get; set; }

        [DisplayName("Civil Status")]
        public string CivilStatusName { get; set; }
    }
}