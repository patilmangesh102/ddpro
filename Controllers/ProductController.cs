using Microsoft.AspNetCore.Mvc;
using ProductApp.Models;

namespace ProductApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductDBContext dbs;
        private readonly IWebHostEnvironment env;
        public ProductController(ProductDBContext Dbs, IWebHostEnvironment Env)
        {
            dbs = Dbs;
            env = Env;
        }
        public IActionResult Index()
        {
            var data = dbs.Products.ToList();
            return View(data);
        }

        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(Product prod)
        {
            if(prod.Imagefile != null)
            {
                string fileName=Guid.NewGuid().ToString() + Path.GetExtension(prod.Imagefile.FileName);
                string folder = Path.Combine(env.WebRootPath, "Images");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await prod.Imagefile.CopyToAsync(stream);
                }
                prod.ImageUrl = fileName;
            }

            dbs.Products.Add(prod);
            await dbs.SaveChangesAsync();
            return RedirectToAction("Index");
           
        }
        
        public IActionResult Edit(int ProductId)
        {
            var product = dbs.Products.Find(ProductId);    
            return View(product);
        }
        //[HttpPost]
        //public IActionResult Edit(Product prro)
        //{
        //    return View();
        //}

        public IActionResult Delete()
        {
            return View();
        }

    }
}
