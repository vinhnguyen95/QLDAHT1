namespace CMS.Models
{
  public class Enums
  {
    public const string CONTRACT_STATUS = "ContractStatus";

    public enum ContractStatus
    {
      //Tất cả
      All = 0,
      //Đã duyệt
      Approved = 1,
      //Chưa duyệt
      Pending = 2,
      //Từ chối
      Reject = 3,
      //Thanh lý
      Liquidated = 4
    }

    public enum PaymentMethod
    {
      WithoutInspectionPhase = 0,
      WithInspectionPhase = 1
    }
    public enum PaymentStatus
    {
      Paid = 1,
      TranferedAccountant = 0
    }

    public enum ReportType
    {
      BudgetTotal = 0,
      BudgetByProvider = 1,
      FeeByBeneficier = 2
    }

    public enum PaymentDetailStatus
    {
      Enable = 1,
      Disable = 0
    }

    public enum AppendixType
    {
      Time = 1,
      Value = 2,
      Product = 3
    }
  }
}