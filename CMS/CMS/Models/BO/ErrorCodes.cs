namespace CMS.Models.BO
{
    public class ErrorCodes
    {
        public const int UNEXPECTED_ERROR = 0;
        public const int CONTRACT_DELETE_STATUS_IS_COMPLETED = 1;
        public const int CONTRACT_HAS_NOT_PAID_REQUEST = 2;
        public const int IMPORT_FILE_LENGTH_ZERO = 3;
        public const int EDIT_NOT_PENDING_OR_REJECTED_CONTRACT = 4;
        public const int DELETE_NOT_PENDING_OR_REJECTED_CONTRACT = 5;
        public const int CONTRACT_HAS_RELATED_PRODUCT = 6;
        public const int CONTRACT_HAS_RELATED_PAYMENT_REQUEST = 7;
        public const int CONTRACT_HAS_RELATED_PAYMENT_INFO = 8;
        public const int CONTRACT_HAS_RELATED_APPENDIX = 9;
        public const int CONTRACT_TOTALVALUE_COMPARE_VALUE_REQUEST = 10;
    }
}