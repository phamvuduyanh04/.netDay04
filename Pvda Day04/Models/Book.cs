using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pvda_Day04.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public string Image { get; set; }
        public float Price { get; set; }
        public int TotalPage { get; set; }
        public string Sumary { get; set; }

        // Danh sách các cuốn sách mẫu
        public static List<Book> GetBookList()
        {
            return new List<Book>()
            {
                new Book()
                {
                    Id = 1,
                    Title = "Chí Phèo",
                    AuthorId = 1,
                    GenreId = 1,
                    Image = "/images/products/b1.jpg",
                    Price = 50000,
                    TotalPage = 250,
                    Sumary = "Tác phẩm nổi tiếng của Nam Cao"
                },
                new Book()
                {
                    Id = 2,
                    Title = "Lập trình C#",
                    AuthorId = 2,
                    GenreId = 2,
                    Image = "/images/products/b2.jpg",
                    Price = 120000,
                    TotalPage = 300,
                    Sumary = "Giới thiệu ngôn ngữ lập trình C#"
                },
                new Book()
                {
                    Id = 3,
                    Title = "ASP.NET Core MVC",
                    AuthorId = 3,
                    GenreId = 2,
                    Image = "/images/products/b3.jpg",
                    Price = 150000,
                    TotalPage = 350,
                    Sumary = "Phát triển ứng dụng web với ASP.NET Core"
                }
            };
        }

        // Lấy 1 book theo Id
        public static Book GetBookById(int id)
        {
            return GetBookList().FirstOrDefault(b => b.Id == id);
        }

        // Danh sách Authors (dùng cho ComboBox)
        public static List<SelectListItem> Authors { get; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Nam Cao" },
            new SelectListItem { Value = "2", Text = "Nguyễn Văn A" },
            new SelectListItem { Value = "3", Text = "Trần Thị B" },
            new SelectListItem { Value = "4", Text = "Thích Nhất Hạnh" }
        };

        // Danh sách Genres (dùng cho ComboBox)
        public static List<SelectListItem> Genres { get; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "1", Text = "Truyện ngắn" },
            new SelectListItem { Value = "2", Text = "Sách học đường" },
            new SelectListItem { Value = "3", Text = "Sách kỹ thuật" },
            new SelectListItem { Value = "4", Text = "Truyện cười" }
        };
    }
}
