using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Presentation_Layer.Controllers;
[Authorize]
public class EmployeeController(IEmployeeService Service, ILogger<EmployeeController> logger,
    IWebHostEnvironment env, IMapper mapper, IDepartmentService departmentService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? searchValue)
    {
        if (string.IsNullOrWhiteSpace(searchValue))
            return View(await Service.GetAllAsync());
        return View( await Service.GetAllAsync(searchValue));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var departments = await departmentService.GetAllNames().ToListAsync();
        var selectList = new SelectList(departments, "Id", "Name");
        ViewBag.DepartmentName = selectList;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] EmployeeRequest request)
    {
        // Validation => Server side
        if (!ModelState.IsValid)
            return View(request);
        try
        {
            var result = await Service.AddAsync(request);
            if (result > 0)
            {
                TempData["Message"] = "Employee Added Successfully!";
                return RedirectToAction(nameof(Index));
            }
            TempData["Message"] = "Employee Can Not Be Added!";
            //ModelState.AddModelError(string.Empty, "Unable to add a Employee right now!");

        }
        catch (Exception e)
        {
            if (env.IsDevelopment())
                ModelState.AddModelError(string.Empty, e.Message);
            else
                logger.LogError(e.Message);
        }
        return View(request);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {   
        (bool flowControl, IActionResult? value, EmployeeDetailsResponse? Employee) = await ValidateEmployeeId(id);
        if (!flowControl)
            return value;
        return View(Employee);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        (bool flowControl, IActionResult? value, EmployeeDetailsResponse? Employee) = await ValidateEmployeeId(id);
        if (!flowControl)
            return value;
        var departments = await departmentService.GetAllNames().ToListAsync();
        var selectList = new SelectList(departments, "Id", "Name", Employee!.DepartmentId); // add selected one
        ViewBag.DepartmentName = selectList; 

        return View(mapper.Map<EmployeeUpdateRequest>(Employee));
    }


    [HttpPost]
    public IActionResult Edit([FromRoute] int? id, EmployeeUpdateRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);
        if (!id.HasValue)
            return BadRequest();
        if (id.Value != request.Id)
            return BadRequest();

        try
        {
            var result = Service.Update(request);
            if (result > 0)
                return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, "Unable to Update a Employee right now!");
        }
        catch (Exception e)
        {
            if (env.IsDevelopment())
                ModelState.AddModelError(string.Empty, e.Message);
            else
                logger.LogError(e.Message);
        }
        return View(request);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (!id.HasValue)
            return BadRequest();
        var Employee = await Service.GetByIdAsync(id.Value);
        if (Employee is null)
            return NotFound();
        return View(Employee);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> ConfirmDelete(int? id)
    {
        if (!id.HasValue)
            return BadRequest();
        var Employee = await Service.GetByIdAsync(id.Value);
        try
        {
            var isDeleted = await Service.DeleteAsync(id.Value);
            if (isDeleted > 0)
                return RedirectToAction(nameof(Index));
            else
                return BadRequest();
        }
        catch (Exception e)
        {
            if (env.IsDevelopment())
                ModelState.AddModelError(string.Empty, e.Message);
            else
                logger.LogError(e.Message);
        }

        return View(Employee);
    }
    private async Task<(bool flowControl, IActionResult? value, EmployeeDetailsResponse? Employee)> ValidateEmployeeId(int? id)
    {

        EmployeeDetailsResponse? employee = default!;
        if (!id.HasValue)
        {
            return (flowControl: false, value: BadRequest(), Employee: employee);
        }
        employee = await Service.GetByIdWithIncludeAsync(id.Value);
        if (employee is null)
            return (flowControl: false, value: NotFound(), Employee: employee);
        return (flowControl: true, value: null, Employee: employee);
    }
}
