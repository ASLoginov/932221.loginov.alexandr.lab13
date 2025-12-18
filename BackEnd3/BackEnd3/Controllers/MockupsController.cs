using Microsoft.AspNetCore.Mvc;

namespace Backend3.Controllers;

public class MockupsController : Controller
{
    public IActionResult Index() => View();
}

