using Microsoft.EntityFrameworkCore;
using MovieRazorPages.Models;

namespace MovieRazorPages.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial data
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Сам удома",
                    Director = "Кріс Коламбус",
                    Genre = "Комедія, Сімейний",
                    Year = 1990,
                    PosterUrl = "/posters/home-alone.jpg",
                    Description = "8-річний хлопчик залишається вдома один на Різдво і повинен захистити свій будинок від двох грабіжників, використовуючи кумедні пастки."
                },
                new Movie
                {
                    Id = 2,
                    Title = "Гра на пониження",
                    Director = "Адам Маккей",
                    Genre = "Драма, Біографія",
                    Year = 2015,
                    PosterUrl = "/posters/the-big-short.jpg",
                    Description = "Група фінансистів передбачає крах житлового ринку США 2008 року і вирішує заробити на цьому, протистоячи великим банкам."
                },
                new Movie
                {
                    Id = 3,
                    Title = "Похмілля",
                    Director = "Тодд Філліпс",
                    Genre = "Комедія",
                    Year = 2009,
                    PosterUrl = "/posters/hangover.jpg",
                    Description = "Троє друзів прокидаються після мальчишника в Лас-Вегасі без жодних спогадів про минулу ніч і повинні знайти зниклого нареченого."
                },
                new Movie
                {
                    Id = 4,
                    Title = "Безмежний",
                    Director = "Ніл Бергер",
                    Genre = "Трилер, Наукова фантастика",
                    Year = 2011,
                    PosterUrl = "/posters/limitless.jpg",
                    Description = "Письменник-невдаха відкриває таємничий препарат, який дозволяє йому використовувати 100% свого мозку, але це має небезпечні наслідки."
                },
                new Movie
                {
                    Id = 5,
                    Title = "Форсаж",
                    Director = "Роб Коен",
                    Genre = "Бойовик, Гонки",
                    Year = 2001,
                    PosterUrl = "/posters/fast-furious.jpg",
                    Description = "Офіцер поліції під прикриттям проникає в світ нелегальних вуличних гонок, щоб розслідувати серію пограбувань вантажівок."
                },
                new Movie
                {
                    Id = 6,
                    Title = "Потреба в швидкості",
                    Director = "Скотт Во",
                    Genre = "Бойовик, Гонки",
                    Year = 2014,
                    PosterUrl = "/posters/need-for-speed.jpg",
                    Description = "Вуличний гонщик прагне помститися багатому бізнес-партнеру, який підставив його, беручи участь у перегонах через всю країну."
                },
                new Movie
                {
                    Id = 7,
                    Title = "Форсаж: Гонки на льоду",
                    Director = "Тім Сторі",
                    Genre = "Бойовик, Гонки",
                    Year = 2023,
                    PosterUrl = "/posters/fast-furious-ice.jpg",
                    Description = "Скандинавські перегони на льоду з неймовірними трюками та високою швидкістю в умовах екстремального холоду."
                },
                new Movie
                {
                    Id = 8,
                    Title = "Сам удома 2: Загублений у Нью-Йорку",
                    Director = "Кріс Коламбус",
                    Genre = "Комедія, Сімейний",
                    Year = 1992,
                    PosterUrl = "/posters/home-alone2.jpg",
                    Description = "Кевін Маккалістер випадково сідає не на той літак і опиняється в Нью-Йорку, де знову зустрічається зі старими ворогами."
                },
                new Movie
                {
                    Id = 9,
                    Title = "Американський пиріг: Возз'єднання",
                    Director = "Джон Гурвіц, Хейден Шлоссберг",
                    Genre = "Комедія",
                    Year = 2012,
                    PosterUrl = "/posters/american-reunion.jpg",
                    Description = "Джим і його друзі збираються разом на зустріч випускників, щоб відсвяткувати і згадати старі добрі часи."
                },
                new Movie
                {
                    Id = 10,
                    Title = "Матриця",
                    Director = "Вачовські",
                    Genre = "Наукова фантастика",
                    Year = 1999,
                    PosterUrl = "/posters/matrix.jpg",
                    Description = "Хакер дізнається від таємничих повстанців про справжню природу його реальності та свою роль у війні проти її контролерів."
                }
            );
        }
    }
}
