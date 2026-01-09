using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using MvcDockerVolumes.Models;

namespace MvcDockerVolumes.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IFileProvider _fileProvider;

    public HomeController(ILogger<HomeController> logger,IWebHostEnvironment env)
    {
        _logger = logger;
        _fileProvider = env.WebRootFileProvider;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult ImageSave()
    {
        return View();
    }

    [HttpPost]
    public  async Task<IActionResult> ImageSave(IFormFile imageFile)
    {
        if(imageFile!= null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await imageFile.CopyToAsync(stream);
        }
        return View();
    }

    public IActionResult ImageShow()
    {
        var images = _fileProvider
            .GetDirectoryContents("images")
            .Where(x => !x.IsDirectory)
            .Select(x => x.Name)
            .ToList();

        return View(images);
    }

    [HttpPost]
    public IActionResult ImageShow(string name)
    {
        var file = _fileProvider.GetDirectoryContents("images").FirstOrDefault(x => !x.IsDirectory && x.Name.Equals(name));
        if (!string.IsNullOrEmpty(file.PhysicalPath))
        {
            System.IO.File.Delete(file.PhysicalPath);
        }
        return RedirectToAction("ImageShow");
    }




}
