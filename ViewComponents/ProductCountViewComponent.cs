using Microsoft.AspNetCore.Mvc;
using SmartGearOnline.Models;
using System.Collections.Generic;

public class ProductCountViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(List<Product> products)
    {
        int count = products.Count;
        return View(count);
    }
}
