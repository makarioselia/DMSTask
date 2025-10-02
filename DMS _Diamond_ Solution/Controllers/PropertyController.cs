using Microsoft.AspNetCore.Mvc;
using Model;
using Service.Interface;

namespace DMS__Diamond__Solution.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IPropertyService _propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        // GET: Property
        public async Task<IActionResult> Index()
        {
            var properties = await _propertyService.GetAllPropertiesAsync();
            return View(properties);
        }

        // GET: Property/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyService.GetPropertyAsync(id);
            if (property == null) return NotFound();
            return View(property);
        }

        // GET: Property/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Property/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeviceProperty property)
        {
            if (ModelState.IsValid)
            {
                await _propertyService.AddPropertyAsync(property);
                return RedirectToAction(nameof(Index));
            }
            return View(property);
        }

        // GET: Property/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var property = await _propertyService.GetPropertyAsync(id);
            if (property == null) return NotFound();
            return View(property);
        }

        // POST: Property/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeviceProperty property)
        {
            if (id != property.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                await _propertyService.UpdatePropertyAsync(property);
                return RedirectToAction(nameof(Index));
            }
            return View(property);
        }

        // GET: Property/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var property = await _propertyService.GetPropertyAsync(id);
            if (property == null) return NotFound();
            return View(property);
        }

        // POST: Property/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _propertyService.DeletePropertyAsync(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
