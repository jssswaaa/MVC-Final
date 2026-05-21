using System;

namespace MVC_Final.Models.Entities
{
    public class LedgerEntry
    {
        public long LedgerEntryId { get; set; }
        public int StudentId { get; set; }
        public int AcademicYearId { get; set; }
        public DateTime EntryDate { get; set; }
        public string EntryType { get; set; }
        public string Description { get; set; }
        public decimal AmountSigned { get; set; }
    }
}
