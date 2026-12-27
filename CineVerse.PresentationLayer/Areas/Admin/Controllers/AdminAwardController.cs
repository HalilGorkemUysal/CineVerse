using CineVerse.BusinessLayer.Abstract;
using CineVerse.EntityLayer.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CineVerse.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminAwardController : Controller
    {
        private readonly IAwardService _awardService;

        public AdminAwardController(IAwardService awardService)
        {
            _awardService = awardService;
        }

        public IActionResult AwardList()
        {
            var values = _awardService.TGetAll();
            return View(values);
        }

        public IActionResult AwardDetail(int id)
        {
            var values = _awardService.TGetAwardsWithMovieAndActorAndDirectorById(id);
            return View(values);
        }

        public IActionResult CreateAward()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateAward(Award award)
        {
            try
            {
                _awardService.TInsert(award);
                return RedirectToAction("AwardList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(award);
            }            
        }

        public IActionResult UpdateAward(int id)
        {
            var value =_awardService.TGetById(id);
            if (value == null)
                return RedirectToAction("AwardList");

            return View(value);
        }

        [HttpPost]
        public IActionResult UpdateAward(Award award)
        {
            try
            {
                _awardService.TUpdate(award);
                return RedirectToAction("AwardList");
            }
            catch (ValidationException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(award);
            }            
        }

        [HttpPost]
        public IActionResult DeleteAward(int id)
        {
            var value = _awardService.TGetById(id);
            if (value != null)
                _awardService.TDelete(value);

            return RedirectToAction("AwardList");
        }
    }
}
