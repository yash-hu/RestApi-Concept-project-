using RestApi.Models;

namespace RestApi.Interface
{
    public interface IStudentManager : IGenericManager<Student,IGenericRepository<Student>>
    {
        public Task<List<Student>> GetAllWithEnrollmentsAsync();
    }
}
