using Microsoft.AspNetCore.Mvc;
using POC.Ajax.Models.Customer;

namespace POC.Ajax.Controllers.Customer;

public class CustomerController : Controller
{
    private static readonly List<CustomerViewModel> customers = [];

    [HttpGet]
    public ActionResult Index()
    {
        var list = customers.OrderBy(x => x.Id);
        return View(list);
    }

    [HttpGet]
    public PartialViewResult List()
    {
        var list = customers.OrderBy(x => x.Id);
        return PartialView("_List", list);
    }

    [HttpGet]
    public ActionResult Details(int id)
    {
        var customer = customers.FirstOrDefault(x => x.Id == id);
        if (customer == null)
            return CustomerNotFound();

        return PartialView("_Details", customer);
    }

    [HttpGet]
    public PartialViewResult Create() => PartialView("_Create");

    [HttpPost]
    public JsonResult Create([FromBody] CustomerViewModel[] request)
    {
        if (request == null || request.Contains(null) || !ModelState.IsValid)
            return InvalidRequest();

        foreach (var customer in request)
        {
            customer.Id = customers.Count > 0 ? customers.Max(x => x.Id) + 1 : 1;
            customers.Add(customer);
        }

        return Json(new
        {
            success = true,
            message = "Customer inserted successfully!"
        });
    }

    [HttpGet]
    public ActionResult Edit(int id)
    {
        var customer = customers.FirstOrDefault(x => x.Id == id);
        if (customer == null)
            return CustomerNotFound();

        return PartialView("_Edit", customer);
    }

    [HttpPost]
    public JsonResult Edit([FromBody] CustomerViewModel request)
    {
        if (request == null || !ModelState.IsValid)
            return InvalidRequest();

        var customer = customers.FirstOrDefault(x => x.Id == request.Id);
        if (customer == null)
            return CustomerNotFound();

        customers.Remove(customer);
        customer.Name = request.Name;
        customer.Birth = request.Birth;
        customer.Gender = request.Gender;
        customers.Add(customer);

        return Json(new
        {
            success = true,
            message = "Customer edited successfully!"
        });
    }

    [HttpGet]
    public ActionResult Delete(int id)
    {
        var customer = customers.FirstOrDefault(x => x.Id == id);
        if (customer == null)
            return CustomerNotFound();

        return PartialView("_Delete", customer);
    }

    [HttpPost]
    public JsonResult Delete([FromBody] CustomerViewModel request)
    {
        if (request == null)
            return InvalidRequest();

        var customer = customers.FirstOrDefault(x => x.Id == request.Id);
        if (customer == null)
            return CustomerNotFound();

        customers.Remove(customer);

        return Json(new
        {
            success = true,
            message = "Customer deleted successfully!"
        });
    }

    private JsonResult CustomerNotFound() => Failure(StatusCodes.Status404NotFound, "Customer not found!");

    private JsonResult InvalidRequest() => Failure(StatusCodes.Status400BadRequest, "Invalid request data!");

    private JsonResult Failure(int statusCode, string message)
    {
        var result = Json(new
        {
            success = false,
            message
        });

        result.StatusCode = statusCode;
        return result;
    }
}
