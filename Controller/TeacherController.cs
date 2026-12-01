using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
[Authorize(Roles = "Teacher")]
public class TeacherController : Controller
{

}
