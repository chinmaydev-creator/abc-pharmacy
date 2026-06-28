using ABCPharmacyWebapi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacyWebapi;

[ApiController]
[Route("/api/")]
public class PharmacyController : ControllerBase
{
    IPharmacyService _pharmacyService;
    public PharmacyController(IPharmacyService pharmacyService)
    {
        _pharmacyService = pharmacyService;
    }

    [HttpPost]
    [Route("addMedicine/")]
    public async Task<ActionResult<MedicineResponseDto>> AddMedicineAsync(MedicineCreateDto medicine)
    {
        try
        {
            var result = await _pharmacyService.AddMedicineDetailsAsync(medicine);
            return Ok(result);
        }
        catch (Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpGet]
    [Route("getMedicine/{medicineId}")]
    public async Task<ActionResult<FullMedicineResponseDto>> GetMedicineAsync(int medicineId)
    {
        var res = await _pharmacyService.GetMedicineDetailsAsync(medicineId);
        if (res == null)
        {
            return NotFound();
        }
        return Ok(res);
    }

    [HttpGet]
    [Route("getAllMedicines")]
    public async Task<ActionResult<MedicineResponseDto[]>> GetAllMedicineAsync()
    {
        var res = await _pharmacyService.GetAllMedicineDetailsAsync();
        if (res == null)
        {
            return NotFound();
        }
        return Ok(res);
    }

    [HttpDelete]
    [Route("removeMedicine/{medicineId}")]
    public async Task<ActionResult> RemoveMedicineAsync(int medicineId)
    {
        try
        {
            var result = await _pharmacyService.RemoveMedicineDetailsAsync(medicineId);
            if (result)
            {
                return Ok("Succesfully removed record.");
            }
            else
            {
                return NotFound();
            }
        }
        catch (Exception)
        {
            return StatusCode(500);
        }
    }

    [HttpPost]
    [Route("updateMedicine/")]
    public async Task<ActionResult> UpdateMedicineAsync(MedicineUpdateDto medicine)
    {
        try
        {
            var result = await _pharmacyService.UpdateMedicineDetailsAsync(medicine);
            if (result)
            {
                return Ok();
            }
            else
            {
                return NotFound();
            }
        }
        catch (Exception)
        {
            return StatusCode(500);
        }
    }
}