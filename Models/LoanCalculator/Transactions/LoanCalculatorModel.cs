using System.Collections.Generic;

namespace ETIIOnlineInquiry.Models.LoanCalculator.Transactions
{
    public class LoanCalculatorModel
    {
        public List<ProjectModel> Project { get; set; }
        public List<UnitModel> UnitModel { get; set; }
        public List<FinschemeModel> Finscheme { get; set; }
        public List<TermsModel> Terms { get; set; }
    }
}