using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Areas.Identity.Pages.Account.Manage;

public class Disable2faModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<Disable2faModel> _logger;
    private readonly ISecurityEventLogger _securityEventLogger;

    public Disable2faModel(
        UserManager<IdentityUser> userManager,
        ILogger<Disable2faModel> logger,
        ISecurityEventLogger securityEventLogger)
    {
        _userManager = userManager;
        _logger = logger;
        _securityEventLogger = securityEventLogger;
    }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        if (!await _userManager.GetTwoFactorEnabledAsync(user))
        {
            throw new InvalidOperationException("Cannot disable 2FA as it is not currently enabled.");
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

        var disable2faResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
        if (!disable2faResult.Succeeded)
        {
            throw new InvalidOperationException("Unexpected error occurred disabling 2FA.");
        }

        _logger.LogInformation("User with ID '{UserId}' has disabled 2fa.", _userManager.GetUserId(User));
        await _securityEventLogger.LogTwoFactorDisabledAsync(user.Email!, user.Id);
        StatusMessage = "2FA has been disabled. You can re-enable it when you setup an authenticator app.";
        
        return RedirectToPage("./TwoFactorAuthentication");
    }
}
