using Microsoft.AspNetCore.Mvc;
using Pvda_Day04.Models;   // namespace Models bạn đã tạo
using System.Linq;

namespace Pvda_Day04.Controllers
{
    public class BookController : Controller
    {
        // Khởi tạo Book
        protected Book book = new Book();

        // Action Index
        public IActionResult Index()

        public IActionResult create()
        {
            // Danh sách Authors và Genres
            ViewBag.Authors = Book.GetAuthors();
            ViewBag.Genres = Book.GetGenres();
            Book model = new Book();
            // Truyền danh sách Book qua View
            var books = Book.GetBookList();
            return View(books);
        }
    }
}
