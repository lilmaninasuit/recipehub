using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Domain.Constants;

namespace RecipeHub.Web.Areas.Admin.Controllers;

/// <summary>
/// Společný základní řadič pro celou Area Admin.
/// Zajišťuje směrování do Area "Admin" a autorizaci pouze pro roli Admin.
/// </summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public abstract class AdminBaseController : Controller
{
}
