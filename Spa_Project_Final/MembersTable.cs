using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spa_Project_Final
{
    class MembersTable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public String First_Name { get; set; }
        public String Middle_Name { get; set; }
        public String Last_Name { get; set; }
        public String Gender { get; set; }
        public DateTime Dob { get; set; }
        public String PhoneNum { get; set; }
        public String Address { get; set; }
        public String Email { get; set; }
        public String HealthCondition { get; set; }
        public String Package_Type { get; set; }
        public String Package_Pax { get; set; }
        public DateTime Package_Start_date { get; set; }
        public byte[] picture { get; set; }
        public int PackId { get; set; }
    }
}
