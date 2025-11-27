using RestApi.Interface;
using RestApi.Manager;
using RestApi.Repository;

namespace RestApi.Extensions
{
    public static class DependencyResolver
    {
        public static void AddAllDependencies(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IAuthManager, AuthManager>();
            serviceCollection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            serviceCollection.AddScoped(typeof(IGenericManager<,>), typeof(GenericManager<,>));
            serviceCollection.AddScoped<IStudentManager,StudentManager>();
            serviceCollection.AddScoped<ISubjectManager, SubjectManager>();
            serviceCollection.AddScoped<IEnrollmentManager, EnrollmentManager>();
        }
    }
}
