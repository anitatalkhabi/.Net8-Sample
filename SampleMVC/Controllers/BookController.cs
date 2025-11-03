using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Rotativa;
using Rotativa.AspNetCore;
using SampleMVC.BLL;
using SampleMVC.Model;
using SampleMVC.Models;
using System.Diagnostics;


namespace SampleMVC.Controllers
{
    public class BookController : Controller
    {

        private readonly IBookService _bookServices;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public BookController(IBookService bookServices, IWebHostEnvironment webHostEnvironment)
        {
            _bookServices = bookServices;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task PopulateData()
        {

            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start();
            for (int i = 46692; i < 200000; i++)
            {
                await _bookServices.CreateBookAsync(new Book
                {
                    Name = "Book" + i,
                    Title = "Title" + i,
                    Description = "Description" + i,
                    bookGenres = 5
                });
            }
            stopwatch.Stop();
            var time = stopwatch.Elapsed;
        }
        public async Task PopulateListdData()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start();
            List<Book> booksToAdd = new List<Book>();
            for (int i = 0; i < 200000; i++)
            {
                booksToAdd.Add(new Book
                {
                    Name = "ListBook" + i,
                    Title = "ListTitle" + i,
                    Description = "ListDescription" + i,
                    bookGenres = 4
                });
            }
            await _bookServices.AddListBook(booksToAdd);
            stopwatch.Stop();
            var time = Stopwatch.StartNew();
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetBooks([DataSourceRequest] DataSourceRequest request)
        {
            var books = await _bookServices.GetBookAsync();
            var bookListWithGenres = books.Select(book => new BookViewModel
            {
                Id = book.Id,
                Name = book.Name,
                Title = book.Title,
                Description = book.Description,
                bookGenres = book.bookGenres,
                ImagePath = book.ImagePath,
                bookGenreString = ((BookGenres)book.bookGenres).ToString()
            });

            var result = await bookListWithGenres.ToDataSourceResultAsync(request);

            return Json(result); 
        }


        [HttpPost]
        public async Task<IActionResult> Create(Book book, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath; 
                    string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName); 
                    string extension = Path.GetExtension(imageFile.FileName); 
                    string newFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
                    string path = Path.Combine(wwwRootPath + "/images/", newFileName);

                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }
                    book.ImagePath = "/images/" + newFileName;
                }
                await _bookServices.CreateBookAsync(book);
                return RedirectToAction("Index");
            }
            var genres = System.Enum.GetValues(typeof(BookGenres)).Cast<BookGenres>().Select(g => new
            {
                Id = (int)g,
                Name = g.ToString()
            }).ToList();

            ViewBag.Genres = genres;
            return View("FormKendo", book);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var books = await _bookServices.GetBookAsync();
            var bookToEdit = books.FirstOrDefault(b => b.Id == id);

            if (bookToEdit == null)
            {
                return NotFound();
            }
            var genres = System.Enum.GetValues(typeof(BookGenres)).Cast<BookGenres>().Select(g => new
            {
                Id = (int)g,
                Name = g.ToString()
            }).ToList();

            ViewBag.Genres = genres;

            return View("Edit", bookToEdit);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Book updatedBook)
        {
            if (id != updatedBook.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _bookServices.EditeBookAsync(id, updatedBook);
                    //return View(updatedBook);
                    //return Redirect("~/Book/Index");
                }
                catch (Exception)
                {
                    return NotFound();
                }
            }
            var genres = System.Enum.GetValues(typeof(BookGenres))
            .Cast<BookGenres>()
            .Select(g => new
            {
                Id = (int)g,
                Name = g.ToString()
            }).ToList();

            ViewBag.Genres = genres;
            //return Redirect("~/Book/Index");
            return View(updatedBook);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int id, [FromForm] Book updatedBook, IFormFile ImageFile)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid data" });
            }

            if (ImageFile != null && ImageFile.Length > 0)
            {
               
                var imagePath = Path.Combine("wwwroot/images", Path.GetFileName(ImageFile.FileName));

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }
                updatedBook.ImagePath = $"/images/{Path.GetFileName(ImageFile.FileName)}"; 
            }

            await _bookServices.EditeBookAsync(id, updatedBook);
            return Json(new { success = true, message = "Book updated successfully" });
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                await _bookServices.DeleteBookAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                if (ex.Message == "Book not found")
                {
                    return NotFound(new { Message = "Book not found" });
                }

                return StatusCode(500, new { Message = "An error occurred while deleting the book." });
            }
        }
        public ActionResult FormKendo()
        {
            var genres = System.Enum.GetValues(typeof(BookGenres)).Cast<BookGenres>().Select(g => new
            {
                Id = (int)g,
                Name = g.ToString()
            }).ToList();

            ViewBag.Genres = genres;
            return View();
        }

        public ActionResult FormAjax()
        {
            return View();
        }
        public IActionResult GetGenres()
        {
            var genres = System.Enum.GetValues(typeof(BookGenres))
                .Cast<BookGenres>()
                .Select(g => new
                {
                    Value = (int)g, 
                    Text = g.ToString() 
                })
                .ToList();

            return Json(genres);
        }
        public async Task<IActionResult> GenerateEditPdf(int id)
        {
            var editViewResult = await Edit(id) as ViewResult;

            if (editViewResult == null || editViewResult.Model == null)
            {
                return NotFound("The Edit view could not be loaded.");
            }

            ViewBag.Genres = System.Enum.GetValues(typeof(BookGenres))
            .Cast<BookGenres>()
            .Select(g => new { Id = (int)g, Name = g.ToString() })
            .ToList();
            
            return new ViewAsPdf("Edit", editViewResult.Model)
            {
                FileName = "BookEdit.pdf"
            };
        }




    }
}
