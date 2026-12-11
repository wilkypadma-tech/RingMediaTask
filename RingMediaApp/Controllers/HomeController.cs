using Microsoft.AspNetCore.Mvc;
using RingMediaApp.Models;
namespace RingMediaApp.Controllers;
public class HomeController : Controller
{
    public IActionResult Index()
    {
        var items = new List<MediaItem>
        {
            new() { Id=1, Title="Wedding Moments", Category="Wedding", ImageUrl="https://images.unsplash.com/photo-1519741497674-611481863552?w=800", Description="Beautiful wedding photography" },
            new() { Id=2, Title="Nature Stories", Category="Nature", ImageUrl="https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=800", Description="Amazing nature views" },
            new() { Id=3, Title="City Life", Category="City", ImageUrl="https://images.unsplash.com/photo-1477959858617-67f85cf4f1df?w=800", Description="City lights and life" },
            new() { Id=4, Title="Food Stories", Category="Food", ImageUrl="https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800", Description="Delicious food photography" },
            new() { Id=5, Title="Travel Diaries", Category="Travel", ImageUrl="https://images.unsplash.com/photo-1469854523086-cc02fe5d8800?w=800", Description="Travel memories" },
            new() { Id=6, Title="Portrait Art", Category="Portrait", ImageUrl="https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=800", Description="Beautiful portraits" }
        };
        return View(items);
    }
    public IActionResult Privacy() { return View(); }
}
