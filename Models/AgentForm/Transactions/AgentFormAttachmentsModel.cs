using System;

namespace ETIIOnlineInquiry.Models.AgentForm.Transactions
{
    public class AgentFormAttachmentsModel
    {
        public long Id { get; set; }
        public int TypeId { get; set; }
        public long AgentFormId { get; set; }
        public string DisplayName { get; set; }
        public string FileName { get; set; }
        public string FileLocation { get; set; }
        public DateTime DateCreated { get; set; }
        public byte[] Content { get; set; } = null;
    }
}