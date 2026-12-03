using Chincisan_Laura_Lab2.Models;

namespace Chincisan_Laura_Lab2.ViewModels
{
    //clasa folosita pe pagina Index a categoriilor
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
