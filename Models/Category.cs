using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Chincisan_Laura_Lab2.Models
{
    public class Category
    {
        public int ID { get; set; }

        [Display(Name = "Category Name")]
        public string CategoryName { get; set; }

        //lista cu legaturile dintre categorie si carti
        public ICollection<BookCategory>? BookCategories { get; set; }
    }
}
