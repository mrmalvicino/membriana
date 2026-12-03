using Contracts.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Mvc.Areas.Admin.ViewModels;
using Mvc.Authentication;
using Mvc.Clients.Interfaces;
using System.Globalization;
using System.Numerics;

namespace Mvc.Areas.Admin.Controllers;

/// <summary>
/// Controlador principal para el Dashboard del Back Office (Admin).
/// </summary>
[Area("Admin")]
[Authorize(Policy = AuthorizationPolicies.Backoffice)]
public class DashboardController : Controller
{
    private readonly IPaymentClient _paymentClient;
    private readonly IMemberStatusClient _memberStatusClient;
    private readonly IUserClient _userClient;

    public DashboardController(
        IPaymentClient paymentClient,
        IUserClient userClient,
        IMemberStatusClient memberStatusClient
    )
    {
        _paymentClient = paymentClient;
        _userClient = userClient;
        _memberStatusClient = memberStatusClient;
    }

    /// <summary>
    /// Muestra el Dashboard.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var loggedUserContext = await _userClient.GetLoggedUserContextAsync();

        var months = GetLastSixMonths(DateTime.Today);

        var totalIncomeByMonth = await GetTotalIncomeByMonthAsync(
            loggedUserContext.OrganizationId,
            months
        );

        var activeMembersByMonth = await GetMemberCountsByMonthAsync(
            loggedUserContext.OrganizationId,
            months,
            MemberStatus.Active
        );

        var inactiveMembersByMonth = await GetMemberCountsByMonthAsync(
            loggedUserContext.OrganizationId,
            months,
            MemberStatus.Inactive
        );

        var firstTimeSignupsByMonth = await GetFirstTimeSignupsByMonthAsync(
            loggedUserContext.OrganizationId,
            months
        );

        var firstTimeCancellationsByMonth = await GetFirstTimeCancellationsByMonthAsync(
            loggedUserContext.OrganizationId,
            months
        );

        var dashboard = new DashboardViewModel
        {
            OrganizationName = loggedUserContext.OrganizationName,
            MonthlyIncome = totalIncomeByMonth[^1],
            MonthlyIncomeVariationPercent = CalculateVariationPercent(totalIncomeByMonth),
            ActiveMembersCount = activeMembersByMonth[^1],
            ActiveMembersVariationPercent = CalculateVariationPercent(activeMembersByMonth),
            InactiveMembersCount = inactiveMembersByMonth[^1],
            InactiveMembersVariationPercent = CalculateVariationPercent(inactiveMembersByMonth),
            MonthlySignupsCount = firstTimeSignupsByMonth[^1],
            MonthlySignupsVariationPercent = CalculateVariationPercent(firstTimeSignupsByMonth),
            MonthlyCancellationsCount = firstTimeCancellationsByMonth[^1],
            MonthlyCancellationsVariationPercent = CalculateVariationPercent(firstTimeCancellationsByMonth),
            Months = months.Select(GetMonthLabel).ToList(),
            TotalIncomeByMonth = totalIncomeByMonth,
            ActiveMembersByMonth = activeMembersByMonth,
            SignupsByMonth = firstTimeSignupsByMonth,
            CancellationsByMonth = firstTimeCancellationsByMonth
        };

        return View(dashboard);
    }

    private async Task<List<decimal>> GetTotalIncomeByMonthAsync(
        int organizationId,
        List<DateTime> months
    )
    {
        var payments = new List<decimal>(months.Count);

        foreach (var month in months)
        {
            payments.Add(
                await _paymentClient.GetMonthlyIncomeAsync(
                    organizationId,
                    month.Year,
                    month.Month
                )
            );
        }

        return payments;
    }

    private async Task<List<int>> GetMemberCountsByMonthAsync(
        int organizationId,
        List<DateTime> months,
        MemberStatus status
    )
    {
        var counts = new List<int>(months.Count);

        foreach (var month in months)
        {
            counts.Add(
                await _memberStatusClient.CountMembersWithStatusAsync(
                    organizationId,
                    month.Year,
                    month.Month,
                    status
                )
            );
        }

        return counts;
    }

    private async Task<List<int>> GetFirstTimeSignupsByMonthAsync(
        int organizationId,
        List<DateTime> months
    )
    {
        var counts = new List<int>(months.Count);

        foreach (var month in months)
        {
            counts.Add(
                await _memberStatusClient.CountFirstTimeSignupsAsync(
                    organizationId,
                    month.Year,
                    month.Month
                )
            );
        }

        return counts;
    }

    private async Task<List<int>> GetFirstTimeCancellationsByMonthAsync(
        int organizationId,
        List<DateTime> months
    )
    {
        var counts = new List<int>(months.Count);

        foreach (var month in months)
        {
            counts.Add(
                await _memberStatusClient.CountFirstTimeCancellationsAsync(
                    organizationId,
                    month.Year,
                    month.Month
                )
            );
        }
        return counts;
    }

    private static List<DateTime> GetLastSixMonths(DateTime referenceDate)
    {
        var firstDayOfCurrentMonth = new DateTime(referenceDate.Year, referenceDate.Month, 1);

        return Enumerable.Range(0, 6)
            .Select(offset => firstDayOfCurrentMonth.AddMonths(offset - 5))
            .ToList();
    }

    private static string GetMonthLabel(DateTime month)
    {
        var culture = CultureInfo.GetCultureInfo("es-AR");
        var abbreviatedMonth = culture.DateTimeFormat.GetAbbreviatedMonthName(month.Month);
        abbreviatedMonth = abbreviatedMonth.TrimEnd('.');

        return culture.TextInfo.ToTitleCase(abbreviatedMonth);
    }

    private static decimal CalculateVariationPercent<T>(IReadOnlyList<T> values)
        where T : INumber<T>
    {
        if (values.Count < 2)
        {
            return 0m;
        }

        var current = values[^1];
        var previous = values[^2];

        if (previous == T.Zero)
        {
            return current == T.Zero ? 0m : 100m;
        }

        decimal currentDec = decimal.CreateChecked(current);
        decimal previousDec = decimal.CreateChecked(previous);

        return Math.Round(((currentDec - previousDec) / previousDec) * 100m, 1);
    }
}
