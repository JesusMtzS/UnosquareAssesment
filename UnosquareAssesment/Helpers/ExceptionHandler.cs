
using Microsoft.AspNetCore.Mvc;
using System;
using UnosquareAssesment.Models.DTOs;
using UnosquareAssesment.Models.Entities;

namespace UnosquareAssesment.Helpers
{
    public class ExceptionHandler<IActionResult> : ControllerBase
    {
        //public async IActionResult HandlerMethod(Func<Task<IActionResult>> method)
        //public async Task<IActionResult> HandlerMethod(Func<IActionResult> method)
        //{
        //    try
        //    {
        //        //return Ok(method.Invoke()); 
        //    }
        //    catch (KeyNotFoundException ex)
        //    {
        //        //return NotFound(new { ex.Message });
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        //return NotFound(new { ex.Message });
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        //return BadRequest(new { Message = ex.Message });
        //    }
        //}
    }
}
