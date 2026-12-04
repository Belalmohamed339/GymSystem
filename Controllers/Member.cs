using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class Member : Controller
    {
        private readonly IMemberService _memberService;

        public Member(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllMembers();
            return View(members);
        }


        public async Task<IActionResult> Details(int id)
        {
            var member = await _memberService.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }
    }
}
