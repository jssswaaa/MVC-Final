using MVC_Final.Data;
using MVC_Final.Models.ViewModels;

namespace MVC_Final.Services
{
    public class AssessmentService
    {
        private readonly AssessmentRepository _repository;

        public AssessmentService()
        {
            _repository = new AssessmentRepository();
        }

        public class AssessmentComputationResult
        {
            public decimal TuitionPerUnit { get; set; }
            public decimal UnitCount { get; set; }
            public decimal TuitionTotal { get; set; }
            public decimal RegistrationFee { get; set; }
            public decimal MiscFee { get; set; }
            public decimal LabFee { get; set; }
            public decimal BaseAmount { get; set; }
            public decimal ScholarshipDeduction { get; set; }
            public decimal DiscountDeduction { get; set; }
            public decimal AdjustedBase { get; set; }
            public decimal AssessedSoFar { get; set; }
            public decimal TargetPercentage { get; set; }
            public decimal TermTargetAmount { get; set; }
            public decimal DueAmount { get; set; }
            public decimal PrelimGross { get; set; }
            public decimal MidtermGross { get; set; }
            public decimal SemiFinalGross { get; set; }
            public decimal FinalGross { get; set; }

            // Incremental amount charged per period
            public decimal PrelimFinalAmount { get; set; }
            public decimal MidtermFinalAmount { get; set; }
            public decimal SemiFinalFinalAmount { get; set; }
            public decimal FinalFinalAmount { get; set; }
        }

        public AssessmentComputationResult ComputeAssessment(int studentId, int academicYearId, string termCode, int? scholarshipId, int? discountId)
        {
            var fees = _repository.GetFeeComponents(studentId, academicYearId);
            var tuitionTotal = decimal.Round(fees.UnitsEnrolled * fees.TuitionPerUnit, 2, System.MidpointRounding.AwayFromZero);
            var baseTotal = decimal.Round(tuitionTotal + fees.RegistrationFee + fees.MiscFee + fees.LabFee, 2, System.MidpointRounding.AwayFromZero);
            var assessedSoFar = _repository.GetAssessedSoFar(studentId, academicYearId);

            var scholarship = _repository.GetScholarshipById(scholarshipId);
            var discount = _repository.GetDiscountById(discountId);
            var scholarshipDeduction = ComputeDeduction(baseTotal, scholarship);
            var discountDeduction = ComputeDeduction(baseTotal, discount);

            var adjustedBase = baseTotal - scholarshipDeduction - discountDeduction;
            if (adjustedBase < 0) adjustedBase = 0;

            var targetPct = GetTargetPct(termCode);
            var targetAmount = decimal.Round(adjustedBase * targetPct, 2, System.MidpointRounding.AwayFromZero);
            var due = targetAmount - assessedSoFar;

            return new AssessmentComputationResult
            {
                TuitionPerUnit = fees.TuitionPerUnit,
                UnitCount = fees.UnitsEnrolled,
                TuitionTotal = tuitionTotal,
                RegistrationFee = fees.RegistrationFee,
                MiscFee = fees.MiscFee,
                LabFee = fees.LabFee,
                BaseAmount = baseTotal,
                ScholarshipDeduction = scholarshipDeduction,
                DiscountDeduction = discountDeduction,
                AdjustedBase = adjustedBase,
                AssessedSoFar = assessedSoFar,
                TargetPercentage = targetPct,
                TermTargetAmount = targetAmount,
                DueAmount = due > 0 ? due : 0,
                PrelimGross = decimal.Round(adjustedBase * 0.53m, 2, System.MidpointRounding.AwayFromZero),
                MidtermGross = decimal.Round(adjustedBase * 0.64m, 2, System.MidpointRounding.AwayFromZero),
                SemiFinalGross = decimal.Round(adjustedBase * 0.75m, 2, System.MidpointRounding.AwayFromZero),
                FinalGross = decimal.Round(adjustedBase * 1.00m, 2, System.MidpointRounding.AwayFromZero),

                // Incremental per-period charges (cumulative % minus previous)
                PrelimFinalAmount      = decimal.Round(adjustedBase * 0.53m, 2, System.MidpointRounding.AwayFromZero),
                MidtermFinalAmount     = decimal.Round(adjustedBase * (0.64m - 0.53m), 2, System.MidpointRounding.AwayFromZero),
                SemiFinalFinalAmount   = decimal.Round(adjustedBase * (0.75m - 0.64m), 2, System.MidpointRounding.AwayFromZero),
                FinalFinalAmount       = decimal.Round(adjustedBase * (1.00m - 0.75m), 2, System.MidpointRounding.AwayFromZero)
            };
        }

        private static decimal GetTargetPct(string termCode)
        {
            switch (termCode)
            {
                case "PRELIM": return 0.53m;
                case "MIDTERM": return 0.64m;
                case "SEMI_FINAL": return 0.75m;
                case "FINAL": return 1.00m;
                default: return 0m;
            }
        }

        private static decimal ComputeDeduction(decimal baseAmount, AdjustmentOptionVm option)
        {
            if (option == null)
            {
                return 0m;
            }

            if (option.DeductionType == "PERCENT")
            {
                return decimal.Round(baseAmount * (option.Value / 100m), 2, System.MidpointRounding.AwayFromZero);
            }

            return option.Value < 0 ? 0 : decimal.Round(option.Value, 2, System.MidpointRounding.AwayFromZero);
        }
    }
}
