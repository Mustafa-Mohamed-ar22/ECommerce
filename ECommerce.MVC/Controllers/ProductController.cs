using AutoMapper;
using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using ECommerce.Core.Constants;
using ECommerce.Infrastructure.Services;

namespace ECommerce.MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepo productService;
        private readonly ICategoryRepo categoryService;
        private readonly IImageRepo imageService;
        private readonly IMapper mapper;
        private readonly ILogger<ProductController> logger;
        private readonly IReviewRepo reviewService;

        public ProductController(IProductRepo productService, ICategoryRepo categoryService,
            IImageRepo imageService, IMapper mapper, ILogger<ProductController> logger,
            IReviewRepo reviewService)
        {
            this.productService = productService;
            this.categoryService = categoryService;
            this.imageService = imageService;
            this.mapper = mapper;
            this.logger = logger;
            this.reviewService = reviewService;
        }
        [HttpGet]
        public async Task<IActionResult> SearchProducts(string q)
        {
            var products = await productService.GetAllProductsWithDetailsAsync();

            if (!string.IsNullOrEmpty(q) && !string.IsNullOrWhiteSpace(q))
            {
                products = products.Where(x => x.Name.ToLower().Contains(q.ToLower())).ToList();
            }

            var productVMs = mapper.Map<List<ProductVM>>(products);
            return PartialView("_ProductTable", productVMs);
        }
        [HttpGet]
        public async Task<IActionResult> FilterByCategory(int catId)
        {
            var products = await productService.GetAllProductsWithDetailsAsync();

            if (catId != -1)
            {
                products = products.Where(x => x.CategoryId == catId).ToList();
            }

            var productVMs = mapper.Map<List<ProductVM>>(products);
            return PartialView("_ProductTable", productVMs);
        }
        //[HttpGet]
        //public async Task<IActionResult> Index(int catId = -1)
        //{
        //    ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name");

        //    var products = await productService.GetAllProductsWithDetailsAsync();

        //    if (catId != -1)
        //    {
        //        products = products.Where(x => x.CategoryId == catId).ToList();
        //    }

        //    var productVMs = mapper.Map<List<ProductVM>>(products);
        //    return View(productVMs);
        //}
        [HttpGet]
        public async Task<IActionResult> Index(int catId = -1, string q = null)
        {
            var products = await productService.GetAllProductsWithDetailsAsync();
            var productVMs = new List<ProductVM>();
            if (catId != -1)
            {
                products = products.Where(x => x.CategoryId == catId).ToList();
            }
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower();
                products = products.Where(x => x.Name.ToLower().Contains(q) || (x.Description != null && x.Description.ToLower().Contains(q))).ToList();
                 ViewData["SearchQuery"] = q; 
            
            }
            foreach (var product in products)
            {
                var stats = await reviewService.GetProductRatingStatsAsync(product.Id);

                productVMs.Add(new ProductVM
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Discount = product.Discount,
                    StockQuantity = product.StockQuantity,
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category.Name,
                    ImageUrls = product.Images.Select(i => i.ImageURL).ToList(),
                    AverageRating = stats.averageRating,
                    ReviewCount = stats.totalReviews
                });
            }
            ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name");
            return View(productVMs);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Manage(string q = null)
        {
            var products = await productService.GetAllProductsWithDetailsAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower();
                products = products.Where(x => x.Name.ToLower().Contains(q)).ToList();
            }
             var productVMs = products.Select(product => 
            {
                 return new ProductVM
                 {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Discount = product.Discount,
                    StockQuantity = product.StockQuantity,
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category.Name,
                    ImageUrls = product.Images.Select(i => i.ImageURL).ToList(),
                 };
            }).ToList();
            
             productVMs = new List<ProductVM>();
             foreach (var product in products)
            {
                var stats = await reviewService.GetProductRatingStatsAsync(product.Id);
                productVMs.Add(new ProductVM
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Discount = product.Discount,
                    StockQuantity = product.StockQuantity,
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category.Name,
                    ImageUrls = product.Images.Select(i => i.ImageURL).ToList(),
                    AverageRating = stats.averageRating,
                    ReviewCount = stats.totalReviews
                });
            }

            return View(productVMs);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await productService.GetProductWithImagesAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Product not found";
                return RedirectToAction("Index");
            }

            var productVM = mapper.Map<ProductVM>(product);
            var stats = await reviewService.GetProductRatingStatsAsync(id);
            productVM.AverageRating = stats.averageRating;
            productVM.ReviewCount = stats.totalReviews;
            return View(productVM);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> AddProduct()
        {
            ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> AddProduct(CreateProductVM productVM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", productVM.CategoryId);
                return View(productVM);
            }

            // Validate category exists
            var category = await categoryService.GetCategoryByIdAsync(productVM.CategoryId);
            if (category == null)
            {
                ModelState.AddModelError("CategoryId", "Selected category does not exist");
                ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name");
                return View(productVM);
            }

            // Validate images
            if (productVM.Images == null || !productVM.Images.Any())
            {
                ModelState.AddModelError("Images", "At least one image is required");
                ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", productVM.CategoryId);
                return View(productVM);
            }

            if (productVM.Images.Count > 10)
            {
                ModelState.AddModelError("Images", "Maximum 10 images allowed");
                ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", productVM.CategoryId);
                return View(productVM);
            }

            try
            {
                // Map CreateProductVM to Product
                var product = mapper.Map<Product>(productVM);

                // Create product 
                await productService.CreateProductAsync(product);

                // Save images to root
                var imageUrls = await imageService.SaveProductImagesAsync(product.Id, productVM.Images);

                // Save image url to database
                await productService.AddProductImagesAsync(product.Id, imageUrls);

                logger.LogInformation("Product created: {ProductId} with {ImageCount} images", product.Id, imageUrls.Count);

                TempData["AddProduct"] = $"Product '{product.Name}' was added successfully with {imageUrls.Count} images";

                return RedirectToAction("Details", new { id = product.Id });
            }
            catch (InvalidOperationException ex)
            {
                // excrption from image
                ModelState.AddModelError("Images", ex.Message);
                ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", productVM.CategoryId);
                return View(productVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating product");
                ModelState.AddModelError("", "An error occurred while creating the product. Please try again.");
                ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", productVM.CategoryId);
                return View(productVM);
            }
        }
        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateProduct(int id)
        {
            var product = await productService.GetProductWithImagesAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Product not found";
                return RedirectToAction("Index");
            }
            var productVM = mapper.Map<UpdateProductVM>(product);
            productVM.ExistingImages = mapper.Map<List<ProductImageVM>>(product.Images);

            ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", product.CategoryId);

            return View(productVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateProduct(UpdateProductVM productVM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", productVM.CategoryId);
                return View(productVM);
            }
            try
            {
                var product = mapper.Map<Product>(productVM);
                product.Id = productVM.Id;

                if (await productService.UpdateProductAsync(product))
                {
                    TempData["UpdateProduct"] = $"Product '{product.Name}' was updated successfully";
                    return RedirectToAction("Details", new { id = product.Id });
                }

                ModelState.AddModelError("", "Error occurred. Please try again later");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating product {ProductId}", productVM.Id);
                ModelState.AddModelError("", "An error occurred while updating the product. Please try again.");
            }
            ViewBag.Categories = new SelectList(await categoryService.GetAllCategoriesAsync(), "Id", "Name", productVM.CategoryId);
            return View(productVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await productService.GetProductWithImagesAsync(id);
                if (product == null)
                {
                    TempData["DeleteProduct"] = "Product not found";
                    return RedirectToAction("Index");
                }
                foreach (var image in product.Images)
                {
                    await imageService.DeleteImageAsync(image.ImageURL);
                }
                if (await productService.DeleteProductAsync(id))
                {
                    TempData["DeleteProduct"] = $"Product '{product.Name}' and its images were deleted successfully";
                    return RedirectToAction("Index");
                }
                TempData["DeleteProduct"] = "Error occurred during delete. Please try again later";
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting product {ProductId}", id);
                TempData["DeleteProduct"] = "Error occurred during delete. Please try again later";
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> DeleteImage(int imageId, int productId)
        {
            try
            {
                var product = await productService.GetProductWithImagesAsync(productId);
                if (product == null)
                {
                    return Json(new { success = false, message = "Product not found" });
                }

                var image = product.Images.FirstOrDefault(i => i.Id == imageId);
                if (image == null)
                {
                    return Json(new { success = false, message = "Image not found" });
                }

                if (product.Images.Count <= 1)
                {
                    return Json(new { success = false, message = "Cannot delete the last image. Product must have at least one image." });
                }
                await imageService.DeleteImageAsync(image.ImageURL);

                await productService.DeleteProductImageAsync(imageId);

                return Json(new { success = true, message = "Image deleted successfully" });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting image {ImageId}", imageId);
                return Json(new { success = false, message = "Error occurred while deleting image" });
            }
        }
    }
}
