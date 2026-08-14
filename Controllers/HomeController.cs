using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ExceptionHandlingCore.Models;
using System.Reflection.Metadata.Ecma335;

namespace ExceptionHandlingCore.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        //Ilogger is to inject a loggin service into controller using Asp.Net Core
        //built in DEPENDENCY INJECTION.
        //DEPENDENCY INJECTION : ASP.NET CORE automatically provides an ILogger<T> for any class.
        //ILoggerHomeContorller) means the logger is scoped to our HomweController.
        //other _logger.LoginInformation("Divided action started");
        //_logger'LogWarning ("potential risky operation")
        //_logger.LogCritical("System crash risk");
        //Asp.net Core Provide Centralized logging like console,debug,eventlog,serilog and nlog
        //all logs from comtrolelrs, middleware and services flow into one pipeline.
       
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Divide(string a, string b)
    {
        //try
        //{
        //    int result = a / b;
        //    return Content($"Resulit: {result}");
        //}
        //catch (Exception ex)
        //{

        //    _logger.LogError(ex, "Error Message");
        //    return RedirectToAction("Error");
        //}
        try
        {
            int c = int.Parse(a.ToString());
            int d = int.Parse(b.ToString());
            int result = c / d;
            return Content($"Result: {result}");
        }
        catch (DivideByZeroException de)
        {
            _logger.LogError(de, "Deide by zero Error");
            return Content("please enter a nummbe otherthan zero");

        }
        catch (OverflowException oe)
        {
            _logger.LogError(oe, "Overflow Error");
            return Content("please enter a number between -2,147,483,648 and 2,147,483,647");

        }
        catch (FormatException fe)
        {
            _logger.LogError(fe, "Format Error");
            return Content("please enter a valid number");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "General Error");
            RedirectToAction("Errors", "Home");
        }
        return View();


    }
    public IActionResult IndexOutofRange()
    {
        try
        {
            int[] a = { 10, 20, 30 };
            //valid indexes are 0 1 3
            int result = a[5];
            return Content($"Result: {result}");
        }
        catch (IndexOutOfRangeException ie)
        {
            _logger.LogError(ie, "Index was outside the bounds of the array");
            return Content("Error: Index was outside the bopunds of the array");
        }
    }


    //public IActionResult Divide(string a, string b)
    //{
    //    try
    //    {
    //        int c = int.Parse(a.ToString());
    //        int d = int.Parse(b.ToString());

    //        int result = c / d;

    //        return Content($"Result : {result}");
    //    }
    //    catch (DivideByZeroException de)
    //    {
    //        _logger.LogError(de, "Divide By Zero Error");
    //        return Content("Please enter a number other than zero");
    //    }
    //    catch (OverflowException oe)
    //    {
    //        _logger.LogError(oe, "Overflow Error");
    //        return Content("Please enter a valid Int32 value");
    //    }
    //    catch (FormatException fe)
    //    {
    //        _logger.LogError(fe, "Format Error");
    //        return Content("Please enter a valid number");
    //    }
    //}
    public IActionResult Errors()
    {
        return View();
    }


    ////    public IActionResult Errors()
    ////{
    ////    ViewBag.ErrorMessage = TempData["ErrorMessage"];
    ////    return View();
    ////}



    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
