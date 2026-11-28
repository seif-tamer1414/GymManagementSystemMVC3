using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            this._membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();
            ViewData["Hamada"] = "Hamada at route";
            ViewBag.Age = 30;
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);

            if (plan is null || !plan.IsActive)
            {
                TempData["Error Message"] = "This plan can't be edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasCurrentMembershipAsync)
            {
                TempData["Error Message"] = "This plan has memberships";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Plan UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(UpdatedPlan);

            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["Error Message"] = "This plan can't be edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembership = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasCurrentMembership)
            {
                TempData["Error Message"] = "This plan has memberships";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = UpdatedPlan.Price;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Description = UpdatedPlan.Description;
            plan.UpdatedAt = DateTime.Now;

            await _planRepository.UpdateAsync(plan, ct);

            return RedirectToAction(nameof(Index));
        }
    }
}
