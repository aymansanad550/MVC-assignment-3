using GymManagementSystemG02.Repositories;
using GymManagementSystemG02.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemG02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        // List All Plans
        public IActionResult Index()
        {
            var plans = _planRepository.GetAll();

            return View(plans); // Passing Plans To The Index View
        }

        // Open The Edit Form Filled With The Plan Data
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid plan id";
                return RedirectToAction(nameof(Index));
            }

            var plan = _planRepository.GetById(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Title"] = "Edit Plan";
            ViewBag.MaxDays = 365;

            var model = new UpdatePlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(model);
        }

        // Save The Changes, Then Redirect (Post / Redirect / Get)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Plan";
                ViewBag.MaxDays = 365;
                return View(model);
            }

            var plan = _planRepository.GetById(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found";
                return RedirectToAction(nameof(Index));
            }

            // Copy only the fields the user is allowed to change
            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;

            var result = _planRepository.Update(plan);

            if (result > 0)
                TempData["SuccessMessage"] = "Plan updated successfully";
            else
                TempData["ErrorMessage"] = "Failed to update the plan";

            return RedirectToAction(nameof(Index));
        }
    }
}
