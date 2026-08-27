using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ETIIOnlineInquiry.Models.AgentForm.Transactions
{
    public class AgentFormModel
    {
        public AgentFormModel()
        {
            AgentFormAttachmentsModel = new List<AgentFormAttachmentsModel>();
        }

        public long Id { get; set; }
        public string GUId { get; set; }
        public string PositionId { get; set; }

        [DisplayName("Position")]
        public string PositionName { get; set; }

        public string NatureId { get; set; }

        [DisplayName("Nature of Organization")]
        public string NatureName { get; set; }

      
        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }

        public string GenderId { get; set; }

        [DisplayName("Gender")]
        public string GenderName { get; set; }

        public string CiviStatusId { get; set; }

        [DisplayName("Civil Status")]
        public string CivilstatusName { get; set; }

        [DisplayName("Date of Birth")]
        public string DateOfBirth { get; set; }

        [DisplayName("TIN")]
        public string TinNo { get; set; }

        [DisplayName("Mobile No. +(63)")]
        public string CellNo { get; set; }

        [DisplayName("Email Addres")]
        public string EmailAddress { get; set; }

        [DisplayName("PRC License No.")]
        public string PRCLicenseNo { get; set; }

        [DisplayName("PRC Date Issue")]
        public string PRCDateIssue { get; set; }

        [DisplayName("PRC Date Expiration")]
        public string PRCDateExpiration { get; set; }

        [DisplayName("Home Building No.")]
        public string HomeBuildingNo { get; set; }

        [DisplayName("Street")]
        public string Street { get; set; }

        public string TownCityId { get; set; }

        [DisplayName("Town - (Province)")]
        public string TownCityName { get; set; }
        public string ProvinceId { get; set; }

        [DisplayName("Town - (Province)")]
        public string ProvinceName { get; set; }

        public string AreaId { get; set; }

        [DisplayName("Area")]
        public string AreaName { get; set; }
        public string ZipCode { get; set; }
        public DateTime DateCreated { get; set; }
        public int? StatusId { get; set; }
        public DateTime? DateUpdateStatus { get; set; }
        public bool IsAgree { get; set; }

        #region Navigate
        public List<AgentFormAttachmentsModel> AgentFormAttachmentsModel { get; set; }
        #endregion
    }
}