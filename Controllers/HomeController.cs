using Microsoft.AspNetCore.Mvc;
using SmartGearOnline.Services;

public class HomeController : Controller
{
    private readonly ITimeService _timeService;

    public HomeController(ITimeService timeService)
    {
        _timeService = timeService;
    }

    public IActionResult Index()
    {
        ViewBag.CurrentTime = _timeService.GetCurrentTime();
        return View();
    }
}
