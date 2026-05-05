using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.BaseEntity
{
    public class BaseEntity<IdType>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public IdType Id { get; set; } = default!;
        public int? CreateBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int DeleteBy { get; set; }   
        public DateTime? DeletedOn { get; set; }
        public int? companyId { get; set; }
        public bool IsAction { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

    
    }
    


    
}
