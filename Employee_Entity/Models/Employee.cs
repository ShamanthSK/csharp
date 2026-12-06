using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_Entity.Models
{
    public class Employee
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Eno { get; set; }

        public string Ename { get; set; }

        public DateTime Doj { get; set; }

        public decimal Sal { get; set; }


    }
}
