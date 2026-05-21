using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using MVC_Final.Models.Entities;


namespace MVC_Final.Models.Entities
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; }
        public string Description { get; set; }
        public decimal Units { get; set; }
        public bool IsActive { get; set; }
    }
}
