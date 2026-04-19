using System.Collections.Generic;

namespace Lab06.ViewModels;

// VIEWMODEL — contine exact datele de care are nevoie View-ul
// Nu expunem modelul de domeniu (Article) direct in View
// Flat — CategoryName in loc de Category.Name, AuthorName in loc de User.Name
public class ArticleIndexViewModel
{
    public List<ArticleViewModel> Articles { get; set; } = new();
    public List<CategoryViewModel> Categories { get; set; } = new();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int? SelectedCategoryId { get; set; }
}