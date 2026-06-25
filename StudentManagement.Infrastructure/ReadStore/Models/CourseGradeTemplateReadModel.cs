using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.Infrastructure.ReadStore.Models;
public class CourseGradeTemplateReadModel
{
        public Guid Id { get; set; }
        public string ComponentCode { get; set; } = default!;
        public string ComponentName { get; set; } = default!;
        public decimal Weight { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsRequired { get; set; }
}
