using MVC_Final.Data;

namespace MVC_Final.Services
{
    public class LedgerService
    {
        private readonly TransactionRepository _transactionRepository;

        public LedgerService()
        {
            _transactionRepository = new TransactionRepository();
        }

        public decimal GetStudentBalance(int studentId, int academicYearId)
        {
            return _transactionRepository.GetCurrentBalance(studentId, academicYearId);
        }
    }
}
