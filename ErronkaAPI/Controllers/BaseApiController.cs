using Microsoft.AspNetCore.Mvc;
using ErronkaAPI.Responses;

namespace ErronkaAPI.Controllers
{
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        // 200 
        protected IActionResult Success<T>(T data, int code, string message = "OK")
        => Ok(ApiResponse<T>.Ok(data, code, message));

        // 200
        protected IActionResult SuccessList<T>(List<T> data, int code, string message = "OK")
        => Ok(ApiResponse<T>.Ok(data, code, message));

        // 201
        protected IActionResult Created<T>(T data, int code, string message = "Zuzen sortu da")
        => StatusCode(201, ApiResponse<T>.Ok(data, code, message));

        // Edozein errore
        protected IActionResult Error(int code, string type, string message, string detail = null)
        => StatusCode(code, ApiError.Create(code, type, message, detail));

        // 404 laburbidea
        protected IActionResult NotFoundError(string detail)
        => Error(404, "NOT_FOUND", "Eskatutakoa ez da aurkitu", detail);
    }
}