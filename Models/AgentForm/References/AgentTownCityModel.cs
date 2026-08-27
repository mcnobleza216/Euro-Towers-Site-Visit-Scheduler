using System.ComponentModel;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentTownCityModel
    {
        [DisplayName("Town City Id")]
        public string TownCityId { get; set; }

        [DisplayName("Town - (Province)")]
        public string TownCityName { get; set; }
        public string ProvinceId { get; set; }
        public string ProvinceName { get; set; }
    }
}