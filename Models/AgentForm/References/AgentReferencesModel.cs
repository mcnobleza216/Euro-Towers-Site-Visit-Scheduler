using System.Collections.Generic;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentReferencesModel
    {
        public AgentReferencesModel()
        {
            agentOrgNatureModel = new List<AgentOrgNatureModel>();
            agentPositionModel = new List<AgentPositionModel>();
            agentGenderModel = new List<AgentGenderModel>();
            agentCivilStatusModel = new List<AgentCivilStatusModel>();
            agentTownCityModel = new List<AgentTownCityModel>();
            agentProvinceModel = new List<AgentProvinceModel>();
            agentAreaModel = new List<AgentAreaModel>();
        }

        public List<AgentOrgNatureModel> agentOrgNatureModel { get; set; }
        public List<AgentPositionModel> agentPositionModel { get; set; }
        public List<AgentGenderModel> agentGenderModel { get; set; }
        public List<AgentCivilStatusModel> agentCivilStatusModel { get; set; }
        public List<AgentTownCityModel> agentTownCityModel { get; set; }
        public List<AgentProvinceModel> agentProvinceModel { get; set; }
        public List<AgentAreaModel> agentAreaModel { get; set; }
    }
}