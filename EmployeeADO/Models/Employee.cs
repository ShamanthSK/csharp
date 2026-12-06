using System.ComponentModel.DataAnnotations;

namespace EmployeeADO.Models
{
    public class Employee
    {
        [Key]
        public int Eno { get; set; }

        [Required] 
        public string Ename { get; set; }
        
        [Required]
        public DateTime Doj { get; set; }


        [Required]
        public decimal Sal { get; set; }
    }

}
