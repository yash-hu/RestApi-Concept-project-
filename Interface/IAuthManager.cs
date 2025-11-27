using RestApi.DTOs;

namespace RestApi.Interface
{
    public interface IAuthManager
    {
        public Task Register(UserDTO userDTO);
        public Task<string> Login(UserDTO userDTO);
    }
}
