using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Areas.Identity.Pages.Account.Manage;

public class GenerateRecoveryCodesModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<GenerateRecoveryCodesModel> _logger;
    private readonly ISecurityEventLogger _securityEventLogger;

    public GenerateRecoveryCodesModel(
        UserManager<IdentityUser> userManager,
        ILogger<GenerateRecoveryCodesModel> logger,
        ISecurityEventLogger securityEventLogger)
    {
        _userManager = userManager;
        _logger = logger;
        _securityEventLogger = securityEventLogger;
    }

    [TempData]
    public string[]? RecoveryCodes { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        var isTwoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
        if (!isTwoFactorEnabled)
        {
            throw new InvalidOperationException("Cannot generate recovery codes for user because they do not have 2FA enabled.");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        var isTwoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
        if (!isTwoFactorEnabled)
        {
            throw new InvalidOperationException("Cannot generate recovery codes for user because they do not have 2FA enabled.");
        }

        var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
        RecoveryCodes = recoveryCodes?.ToArray();

        _logger.LogInformation("User with ID '{UserId}' has generated new 2FA recovery codes.", user.Id);
        await _securityEventLogger.LogRecoveryCodesGeneratedAsync(user.Email!, user.Id);
        StatusMessage = "You have generated new recovery codes.";
        
        return RedirectToPage("./ShowRecoveryCodes");
    }
}
