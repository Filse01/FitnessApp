using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Controllers;

public class BaseController : Controller
{
    // GET
    protected bool IsUserAuthenticated()
    {
        return this.User.Identity.IsAuthenticated;
    }
    protected string? GetUserId()
    {
        string? userId = null;
        bool isAuthenticated = this.IsUserAuthenticated();
        if (isAuthenticated)
        {
            userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
        return userId;
    }
}