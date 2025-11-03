namespace SampleMVC.Models
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int bookGenres { get; set; }
        public string? bookGenreString { get; set; }
        public string? ImagePath { get; set; }


    }
}
