using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartGearOnline.Models;
using SmartGearOnline.Repositories;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.SignalR;
using SmartGearOnline.Hubs;

namespace SmartGearOnline.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<ProductController> _logger;
        private readonly IMemoryCache _cache;
        private readonly IHubContext<ProductHub> _hubContext;

        public ProductController(IProductRepository productRepository,
                                 ICategoryRepository categoryRepository,
                                 ILogger<ProductController> logger,
                                 IMemoryCache cache,
                                 IHubContext<ProductHub> hubContext)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
            _cache = cache;
            _hubContext = hubContext;
        }

        // Product list page with caching
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            try
            {
                if (!_cache.TryGetValue("ProductList", out IEnumerable<Product> products))
                {
                    products = await _productRepository.GetAllAsync();

                    var cacheOptions = new MemoryCacheEntryOptions()
                        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
                    _cache.Set("ProductList", products, cacheOptions);
                }

                return View(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product list in Index action.");
                return View("Error");
            }
        }

        // GET: Product/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name");
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productRepository.AddAsync(product);

                // Clear cache and notify clients
                _cache.Remove("ProductList");
                await _hubContext.Clients.All.SendAsync("ProductAdded", product.Name);

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name");
            return View(product);
        }

        // GET: Product/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: Product/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productRepository.UpdateAsync(product);

                // Clear cache and notify clients
                _cache.Remove("ProductList");
                await _hubContext.Clients.All.SendAsync("ProductUpdated", product.Name);

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: Product/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Product/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productRepository.DeleteAsync(id);

            // Clear cache and notify clients
            _cache.Remove("ProductList");
            await _hubContext.Clients.All.SendAsync("ProductDeleted", id);

            return RedirectToAction(nameof(Index));
        }
    }
}
