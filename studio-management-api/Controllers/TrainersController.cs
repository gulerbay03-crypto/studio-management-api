using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/trainers")]
public class TrainersController(CatalogService service) : ControllerBase
{
    [HttpGet]
public ActionResult<IReadOnlyList<TrainerDto>> GetTrainers()
{
    return Ok(service.GetTrainerList());
}

    [HttpGet("{id:int}/fee")]
    public ActionResult<TrainerFeeDto> GetFee(int id)
    {
        return Ok(service.GetTrainerFee(id));
    }

    [HttpPut("{id:int}/fee")]
    public ActionResult<TrainerFeeDto> UpdateFee(int id, TrainerFeeRequest request)
    {
        return Ok(service.UpdateTrainerFee(id, request));
    }
}
