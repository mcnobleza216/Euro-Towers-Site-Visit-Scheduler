using System.ComponentModel;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentAreaModel
    {
        [DisplayName("Area Id")]
        public string AreaId { get; set; }

        [DisplayName("Area")]
        public string AreaName { get; set; }
        public string TownCityId { get; set; }
        public string ZipCode { get; set; }
    }
}