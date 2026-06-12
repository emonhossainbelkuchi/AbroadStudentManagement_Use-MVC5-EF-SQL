using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCAbroadStudent.Models.ViewModels
{
    public class StudentVM
    {
        public StudentVM()
        {
            this.Universities = new List<University>();
            this.DepartmentList = new List<SelectListItem>();
        }

        public int Id { get; set; }
        [Required(ErrorMessage ="Please entry your Name")]
        public string Name { get; set; }
        [Display(Name = "ApplyDate Date")]
        public System.DateTime ApplyDate { get; set; }
        [Display(Name ="Registration Fee")]
        public decimal RegistrationFee { get; set; }
        [Display(Name ="Active")]
        public bool IsActive { get; set; }
        [Required(ErrorMessage ="Please Entry your Photo")]
        public HttpPostedFileBase Photo { get; set; }
        public string Image { get; set; }
        public Nullable<int> DepartmentId { get; set; }
        public IEnumerable<SelectListItem>DepartmentList { get; set; }
        public virtual Department Department { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<University> Universities { get; set; }
    }
}