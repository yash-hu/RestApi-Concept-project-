using RestApi.Interface;
using RestApi.Models;
using RestApi.Repository;

namespace RestApi.Manager
{
    public class StudentManager : GenericManager<Student,IGenericRepository<Student>>,IStudentManager
    {
        public StudentManager(IGenericRepository<Student> genericRepository):base(genericRepository)
        {
            
        }

        public async Task<List<Student>> GetAllWithEnrollmentsAsync()
        {
           var students = await _repository.GetAllAsync(null, null, null, s => s.Enrollments);
            return students.ToList();
        }
    }
}
