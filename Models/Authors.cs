using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Chincisan_Laura_Lab2.Models
{
    public class Authors
    {
        public int ID { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        //numele complet al autorului, nu se salveaza in baza de date
        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public ICollection<Book>? Books { get; set; }
    }
}
