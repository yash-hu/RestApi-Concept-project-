using RestApi.Interface;
using RestApi.Models;

namespace RestApi.Manager
{
    public class EnrollmentManager:GenericManager<Enrollment,IGenericRepository<Enrollment>>, IEnrollmentManager
    {
        public EnrollmentManager(IGenericRepository<Enrollment> genericRepository):base(genericRepository)
        {
            
        }
    }
}
