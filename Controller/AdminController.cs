using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{

}
