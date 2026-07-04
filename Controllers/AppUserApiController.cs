using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;
using POS.ViewModel;

namespace POS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUserApiController : ControllerBase
    {
        private readonly IAppUserService _appUserService;

        public AppUserApiController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        [HttpPost("InsertUser")]
        public async Task<IActionResult> InsertUser([FromBody] UserInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _appUserService.InsertUserAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetUserProfile/{id}")]
        public async Task<IActionResult> GetUserProfile(long id)
        {
            var result = await _appUserService.GetUserProfileAsync(id);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("UpdateUserProfile")]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UserUpdateRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.Id <= 0)
                return BadRequest("Invalid User Id");

            var result = await _appUserService.UpdateUserProfileAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _appUserService.GetAllUsersAsync();
            return Ok(result);
        }

        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            var result = await _appUserService.DeleteUserAsync(id);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetUserAccess/{userId}")]
        public async Task<IActionResult> GetUserAccess(long userId)
        {
            var result = await _appUserService.GetUserAccessAsync(userId);
            return Ok(result);
        }

        [HttpPut("UpdateUserAccess")]
        public async Task<IActionResult> UpdateUserAccess([FromBody] UserAccessUpdateRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.UserId <= 0)
                return BadRequest("Invalid User Id");

            var result = await _appUserService.UpdateUserAccessAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAllUserAccess")]
        public async Task<IActionResult> GetAllUserAccess()
        {
            var result = await _appUserService.GetAllUserAccessAsync();
            return Ok(result);
        }

        [HttpPost("UploadProfileImage")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> UploadProfileImage(Microsoft.AspNetCore.Http.IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                var folderName = System.IO.Path.Combine("wwwroot", "Images", "Users");
                var pathToSave = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), folderName);
                if (!System.IO.Directory.Exists(pathToSave))
                {
                    System.IO.Directory.CreateDirectory(pathToSave);
                }

                var fileName = System.Guid.NewGuid().ToString() + System.IO.Path.GetExtension(file.FileName);
                var fullPath = System.IO.Path.Combine(pathToSave, fileName);
                var dbPath = System.IO.Path.Combine("Images", "Users", fileName).Replace("\\", "/");

                using (var stream = new System.IO.FileStream(fullPath, System.IO.FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return Ok(new POS.Models.ApiResponse<string> { Success = true, Data = "/" + dbPath, Message = "Image uploaded successfully." });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex}");
            }
        }
    }
}
