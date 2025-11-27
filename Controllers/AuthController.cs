using log4net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestApi.DTOs;
using RestApi.Interface;

namespace RestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthManager authManager) : ControllerBase
    {
        private readonly IAuthManager _authManager = authManager;
        private readonly ILog _log = LogManager.GetLogger(typeof(AuthController));

        [HttpPost]
        [Route("Register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register(UserDTO userDTO)
        {
            try
            {
                await _authManager.Register(userDTO);
                return Ok(new { Message="User Registered Successfully",IsError=false });
            }
            catch (Exception ex)
            {
                _log.Error("Error in Register()", ex);
                return Ok(new { Message = ex.Message, IsError = true });
            }
        }

        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(UserDTO userDTO)
        {
            try
            {
                var token = await _authManager.Login(userDTO);
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                _log.Error("Error in Register()", ex);
                return Ok(new { Message = ex.Message, IsError = true });
            }
        }
    }
}
