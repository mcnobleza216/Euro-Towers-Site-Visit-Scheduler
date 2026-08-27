using System.ComponentModel;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentPositionModel
    {
        [DisplayName("Position Id")]
        public string PositionId { get; set; }

        [DisplayName("Position")]
        public string PositioName { get; set; }
    }
}