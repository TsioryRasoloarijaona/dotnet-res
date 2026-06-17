using Microsoft.AspNetCore.Mvc;
using webapp.Interface;
using webapp.Models;

namespace webapp.Controllers;

public class HomeController : Controller
{
    private readonly IGenericRepository<Owner> _ownerRepository;

    public HomeController(IGenericRepository<Owner> ownerRepository)
    {
        _ownerRepository = ownerRepository;
    }

    public IActionResult Index()
    {
        var owners = _ownerRepository.GetAll<Owner>();
        var owner = owners.FirstOrDefault();
        return View(owner);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}