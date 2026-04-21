using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new WebContext(serviceProvider.GetRequiredService<DbContextOptions<WebContext>>()))
            {
                if (!context.News.Any())
                {
                    context.News.AddRange(
                    new News
                    {
                        Title = "第一個新聞",
                        Content = "新聞的內容1",
                        InsertEmployeeId = 1,
                        UpdateEmployeeId = 1,
                        Click = 0,
                        Enable = true
                    },
                    new News
                    {
                        Title = "第二個新聞",
                        Content = "新聞的內容2，天氣不好",
                        InsertEmployeeId = 1,
                        UpdateEmployeeId = 1,
                        Click = 0,
                        Enable = true
                    }, new News
                    {
                        Title = "第三個新聞",
                        Content = "新聞的內容3，天氣很好",
                        InsertEmployeeId = 1,
                        UpdateEmployeeId = 1,
                        Click = 0,
                        Enable = true
                    });
                    context.SaveChanges();
                }
            }
        }
    }
}