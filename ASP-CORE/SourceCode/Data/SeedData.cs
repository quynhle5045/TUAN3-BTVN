using Microsoft.EntityFrameworkCore;
using _31241025045_LeDiemQuynh.Models;

namespace _31241025045_LeDiemQuynh.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        // Replace the original tutorial records with the shop's own catalog once.
        if (await context.Movies.AnyAsync(x => x.Title == "Hospital Playlist"))
        {
            context.Movies.RemoveRange(context.Movies);
            context.Genres.RemoveRange(context.Genres);
            await context.SaveChangesAsync();
        }

        if (await context.Genres.CountAsync() < 3)
        {
            var genres = new[] { new Genre { Name = "Trang trí nhà" }, new Genre { Name = "Quà lưu niệm" }, new Genre { Name = "Nến & hương thơm" } };
            context.Genres.AddRange(genres);
            await context.SaveChangesAsync();
        }

        if (await context.Movies.CountAsync() < 5)
        {
            var genres = await context.Genres.OrderBy(x => x.ID).Take(3).ToListAsync();
            context.Movies.AddRange(
                new Movie { Title = "Bình hoa Gốm Mộc", Summary = "Bình gốm thủ công với sắc men ấm áp cho góc bàn thêm duyên.", Price = 185000, Rated = 5, GenreID = genres[0].ID, PicturePath = "/images/5c993a7d8e394b43b44b2f7d06768dc2.jpg", ReleaseDate = DateTime.Today },
                new Movie { Title = "Nến thơm Mùa Nắng", Summary = "Hương cam ngọt và gỗ tuyết tùng, dịu dàng cho những tối thư thả.", Price = 129000, Rated = 4.8, GenreID = genres[2].ID, PicturePath = "/images/5c993a7d8e394b43b44b2f7d06768dc2.jpg", ReleaseDate = DateTime.Today },
                new Movie { Title = "Móc khóa Vải Vụn", Summary = "Món quà nhỏ xinh làm từ vải vụn nhiều màu, thân thiện và đáng yêu.", Price = 59000, Rated = 4.7, GenreID = genres[1].ID, PicturePath = "/images/5c993a7d8e394b43b44b2f7d06768dc2.jpg", ReleaseDate = DateTime.Today },
                new Movie { Title = "Khay Gỗ An Yên", Summary = "Khay gỗ tối giản để đặt nến, trang sức hoặc những món đồ thân thương.", Price = 245000, Rated = 4.9, GenreID = genres[0].ID, PicturePath = "/images/5c993a7d8e394b43b44b2f7d06768dc2.jpg", ReleaseDate = DateTime.Today },
                new Movie { Title = "Thiệp Chúc Lành", Summary = "Thiệp giấy mỹ thuật với lời nhắn để bạn gửi trao điều tử tế.", Price = 35000, Rated = 4.6, GenreID = genres[1].ID, PicturePath = "/images/5c993a7d8e394b43b44b2f7d06768dc2.jpg", ReleaseDate = DateTime.Today });
            await context.SaveChangesAsync();
        }
    }
}
