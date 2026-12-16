using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Mvc.Authentication;
using Mvc.Clients.Interfaces;
using Mvc.Controllers;
using Mvc.ViewModels;

namespace Mvc.Areas.Portal.Controllers;

[Area("Portal")]
[Authorize(Policy = AuthorizationPolicies.Portal)]
public class PaymentController : MvcControllerBase
{
	private readonly IPaymentClient _paymentClient;

	public PaymentController(IPaymentClient paymentClient)
	{
		_paymentClient = paymentClient;
	}

	[HttpGet]
	public async Task<IActionResult> Index()
	{
		List<PaymentViewModel> payments = await _paymentClient.GetAllForLoggedUserAsync();
		return View(payments);
	}

	[HttpGet]
	public async Task<IActionResult> Details(int id)
	{
		PaymentViewModel? payment = await _paymentClient.GetByIdForLoggedUserAsync(id);

		if (payment == null)
		{
			return NotFound();
		}

		return View(payment);
	}
}
