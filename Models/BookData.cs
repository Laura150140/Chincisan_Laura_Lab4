using System.Collections.Generic;

namespace Chincisan_Laura_Lab2.Models
{
    //clasa folosita pe pagina Index pentru carti si categorii
    public class BookData
    {
        public IEnumerable<Book> Books { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<BookCategory> BookCategories { get; set; }
    }
}
