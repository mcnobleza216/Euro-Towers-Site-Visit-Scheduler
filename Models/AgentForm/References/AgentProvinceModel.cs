using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace ETIIOnlineInquiry.Models.AgentForm.References
{
    public class AgentProvinceModel
    {
        [DisplayName("Province Id")]
        public string ProvinceId { get; set; }

        [DisplayName("Town - (Province)")]
        public string ProvinceName { get; set; }
        public string GroupName { get; set; }
        public string CountryId { get; set; }
    }
}