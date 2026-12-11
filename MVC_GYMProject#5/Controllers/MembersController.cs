using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MVC_GYMProject_5.Services.Interfaces;
using MVC_GYMProject_5.ViewModels.Members;

namespace MVC_GYMProject_5.Controllers
{
	public class MembersController : Controller
	{
		private readonly IMembersServices _memberService;

		public MembersController(IMembersServices memberService)
		{
			_memberService = memberService;
		}

		#region Create Member
		[HttpGet]
		public IActionResult CreateMember()
			=> View();


		[HttpPost]
		public async Task<IActionResult> CreateMember(CreateMemberViewModel createViewModel, CancellationToken ct)
		{
			if (!ModelState.IsValid)
				return View(createViewModel);

			if (!await _memberService.AddMember(createViewModel, ct))
			{
				TempData["ErrorMessage"] = "Failed to add member";
				return View(createViewModel);

			}
			else
			{
				TempData["SuccessMessage"] = "Member added successfully";
				return RedirectToAction(nameof(Index));

			}
		} 
		#endregion

		public async Task<IActionResult> Index(CancellationToken ct)
		{
			var Members=await _memberService.ShowAllMembers(ct);
			return View(Members);
		}

		public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
		{
			var memberDetails= await _memberService.GetMemberDetailsAsync(id, ct);
			if(memberDetails is null)
			{
				TempData["ErrorMessage"] = "Member not found";
				return RedirectToAction(nameof(Index));

			}

			return View(memberDetails);
			
		}

		#region Update Member
		[HttpGet]
		public async Task<IActionResult> UpdateMember(int id, CancellationToken ct)
		{
			var memberDetails = await _memberService.GetMemberByIDAsync(id, ct);
			if (memberDetails is null)
			{
				TempData["ErrorMessage"] = "Member not found";
				return RedirectToAction(nameof(Index));

			}

			return View(memberDetails);

		}

		[HttpPost]
		public async Task<IActionResult> UpdateMember([FromRoute]int id,UpdateMemberViewModel updateViewModel, CancellationToken ct)
		{
			if (!ModelState.IsValid)
				return View(updateViewModel);

			if (!await _memberService.UpdateMemberAsync( id,updateViewModel, ct))
			{
				ModelState.AddModelError(string.Empty, "Member Failed TO Update");
				return View(updateViewModel);
			}
			else
			{
				TempData["SuccessMessage"] = "Member updated successfully";
				return RedirectToAction(nameof(Index));
			}
		}
		#endregion

		#region Delete Member
		[HttpGet]
		public async Task<IActionResult> DeleteMember(int id, CancellationToken ct)
		{
			var member = await _memberService.GetMemberByIDAsync(id, ct);
			if (member is null)
			{
				TempData["ErrorMessage"] = "Member not found";
				return RedirectToAction(nameof(Index));
			}

			return View(member);
		}

		[HttpPost, ActionName("DeleteMember")]
		public async Task<IActionResult> ConfirmDeleteMember(int id, CancellationToken ct)
		{
			if (!await _memberService.DeleteMemberAsync(id, ct))
			{
				TempData["ErrorMessage"] = "Failed to delete member";
			}
			else
			{
				TempData["SuccessMessage"] = "Member deleted successfully";
			}

			return RedirectToAction(nameof(Index));
		}
		#endregion
	}
}
