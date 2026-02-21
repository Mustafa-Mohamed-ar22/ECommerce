using AutoMapper;
using ECommerce.Core.Constants;
using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.MVC.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepo categoryService;
        private readonly IMapper mapper;
        private readonly IProductRepo productService;

        public CategoryController(ICategoryRepo categoryService, IMapper mapper,IProductRepo productService)
        {
            this.categoryService = categoryService;
            this.mapper = mapper;
            this.productService = productService;
        }
        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Index()
        {
            return View(await categoryService.GetAllCategoriesAsync());
        }
        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> AddCategory()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> AddCategory(CategoryVM categoryVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Category category = mapper.Map<Category>(categoryVM);
                    await categoryService.CreateCategoryAsync(category);
                    TempData["AddCategory"] = $"Category {category.Name} was added successfully";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving. Please try again.");
                    return View(categoryVM);
                }
            }
            return View(categoryVM);
        }
        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateCategory(int Id)
        {
            Category category = await categoryService.GetCategoryByIdAsync(Id);
            CategoryVM model = mapper.Map<Category, CategoryVM>(category);
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> UpdateCategory(CategoryVM categoryVM)
        {
            if(ModelState.IsValid)
            {
                Category category = mapper.Map<CategoryVM,Category>(categoryVM);
                category.Id = (int)categoryVM.Id;
                if(await categoryService.UpdateCategoryAsync(category))
                {
                    TempData["UpdateCategory"] = $"Category {category.Name} was Updated Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error Happend , Please try again later");
            }
            return View(categoryVM);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            return View(await categoryService.GetCategoryByIdAsync(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (await productService.DeleteCaregoryProducts(id))
            {
                if (await categoryService.DeleteCategoryAsync(id))
                {
                    TempData["DeleteCategory"] = $"Category and its all products was Deleted Successfully";
                    return RedirectToAction("Index");
                }
            }
            TempData["DeleteCategory"] = "Error Happend During Delete, Please try again later";
            return RedirectToAction("Index");
        }
    }
}
