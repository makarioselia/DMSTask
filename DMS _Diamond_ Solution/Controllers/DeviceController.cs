using DTO;
using Microsoft.AspNetCore.Mvc;
using Service.Interface;

namespace DMS__Diamond__Solution.Controllers
{
    public class DeviceController : Controller
    {
        private readonly IDeviceService _deviceService;
        private readonly ICategoryService _categoryService;

        public DeviceController(IDeviceService deviceService, ICategoryService categoryService)
        {
            _deviceService = deviceService;
            _categoryService = categoryService;
        }

        // GET: Device
        public async Task<IActionResult> Index()
        {
            var devices = await _deviceService.GetAllDevicesAsync();
            return View(devices);
        }

        // GET: Device/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var vm = new DeviceCreateViewModel
            {
                Categories = categories.ToList()
            };
            return View(vm);
        }

        // POST: Device/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeviceCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = (await _categoryService.GetAllCategoriesAsync()).ToList();
                return View(vm);
            }

            // اربط الجهاز بالكاتيجوري
            vm.Device.CategoryId = vm.SelectedCategoryId;

            await _deviceService.AddDeviceAsync(vm.Device);
            return RedirectToAction(nameof(Index));
        }

        // GET: Device/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0) return BadRequest();

            var device = await _deviceService.GetDeviceByIdAsync(id);
            if (device == null) return NotFound();

            return View(device);
        }

        // GET: Device/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var device = await _deviceService.GetDeviceByIdAsync(id);
            if (device == null) return NotFound();

            var categories = await _categoryService.GetAllCategoriesAsync();
            var vm = new DeviceCreateViewModel
            {
                Device = device,
                SelectedCategoryId = device.CategoryId,
                Categories = categories.ToList()
            };

            return View(vm);
        }

        // POST: Device/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeviceCreateViewModel vm)
        {
            if (id != vm.Device.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.Categories = (await _categoryService.GetAllCategoriesAsync()).ToList();
                return View(vm);
            }

            vm.Device.CategoryId = vm.SelectedCategoryId;

            await _deviceService.UpdateDeviceAsync(vm.Device);
            return RedirectToAction(nameof(Index));
        }

        // GET: Device/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var device = await _deviceService.GetDeviceByIdAsync(id);
            if (device == null) return NotFound();

            return View(device);
        }

        // POST: Device/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _deviceService.DeleteDeviceAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
