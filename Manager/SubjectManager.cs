using RestApi.Interface;
using RestApi.Models;

namespace RestApi.Manager
{
    public class SubjectManager:GenericManager<Subject,IGenericRepository<Subject>>,ISubjectManager
    {
        public SubjectManager(IGenericRepository<Subject> genericRepository):base(genericRepository)
        {
            
        }
    }
}
