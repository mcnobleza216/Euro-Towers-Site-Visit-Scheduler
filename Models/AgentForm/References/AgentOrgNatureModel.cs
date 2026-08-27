using System.ComponentModel;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentOrgNatureModel
    {
        [DisplayName("Nature Id")]
        public string NatureId { get; set; }

        [DisplayName("Nature of Organization")]
        public string NatureName { get; set; }
    }
}