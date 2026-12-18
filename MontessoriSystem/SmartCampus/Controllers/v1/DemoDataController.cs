using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MontessoriSystem.Core.Application.Common;
using SmartCampus.Services;
using System.Net.Mime;

namespace SmartCampus.Controllers.v1
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class DemoDataController : BaseApiController
    {
        private readonly DemoDataService _demoDataService;

        public DemoDataController(DemoDataService demoDataService)
        {
            _demoDataService = demoDataService;
        }

        [HttpPost("Populate")]
        [Consumes(MediaTypeNames.Application.Json)]
        [ProducesResponseType(statusCode: StatusCodes.Status200OK, Type = typeof(GeneralResponse<string>))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Populate()
        {
            var response = new GeneralResponse<string>();
            try
            {
                response.Data = await _demoDataService.PopulateAsync();
                response.result = true;
                response.messages.Add("Datos de ejemplo cargados correctamente.");
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.result = false;
                response.Data = null;
                response.messages.Add("No se pudieron cargar los datos de ejemplo: " + ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}
