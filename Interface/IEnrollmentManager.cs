using RestApi.Models;

namespace RestApi.Interface
{
    public interface IEnrollmentManager : IGenericManager<Enrollment,IGenericRepository<Enrollment>>
    {
    }
}
