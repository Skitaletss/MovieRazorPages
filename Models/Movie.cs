using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MovieRazorPages.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва фільму обов'язкова")]
        [StringLength(200)]
        [Display(Name = "Назва фільму")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Режисер обов'язковий")]
        [StringLength(100)]
        [Display(Name = "Режисер")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "Жанр обов'язковий")]
        [StringLength(50)]
        [Display(Name = "Жанр")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Рік випуску обов'язковий")]
        [Range(1900, 2100, ErrorMessage = "Рік повинен бути між 1900 і 2100")]
        [Display(Name = "Рік випуску")]
        public int Year { get; set; }

        [StringLength(500)]
        [Display(Name = "Шлях до постера")]
        public string? PosterUrl { get; set; }

        [Required(ErrorMessage = "Опис обов'язковий")]
        [StringLength(2000)]
        [Display(Name = "Опис")]
        public string Description { get; set; } = string.Empty;

        [NotMapped]
        [Display(Name = "Постер фільму")]
        public IFormFile? PosterFile { get; set; }
    }
}
