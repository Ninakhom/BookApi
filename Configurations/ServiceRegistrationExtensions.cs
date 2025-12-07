using System.Reflection;

namespace BookApi.Configurations
{
    public static class ServiceRegistrationExtensions
    {
        public static void AddServices(this IServiceCollection services,Assembly assembly)
        {
            var types = assembly.GetTypes();
            var interfaces = types.Where(t => t.IsInterface && t.Namespace != null && t.Namespace.EndsWith("Interfaces"));
            foreach (var @interface in interfaces)
            {
                var q = types.Where(t => t.GetInterfaces().Contains(@interface) && t.Name == @interface.Name.Substring(1));
                if (q.Any())
                {
                    services.AddTransient(@interface, q.First());
                }
            }

        }
    }
}
