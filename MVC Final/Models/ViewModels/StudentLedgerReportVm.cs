using System;
using System.Collections.Generic;
using MVC_Final.Models.Entities;
using System.Web.Mvc;

namespace MVC_Final.Models.ViewModels
{
    public class StudentLedgerReportVm
    {
        public int? SelectedStudentId { get; set; }
        public IEnumerable<SelectListItem> StudentOptions { get; set; }
        
        public Student StudentDetails { get; set; }
        public List<LedgerEntry> Entries { get; set; }
        public decimal TotalBalance { get; set; }
    }
}
