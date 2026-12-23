using Microsoft.Extensions.DependencyInjection;

using PersonalFinTracker.DataAccess;

namespace PersonalFinTracker.Business
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddBusiness(this IServiceCollection services, string connectionString)
		{
			services.AddDataAccess(connectionString);

			return services;
		}
	}
}
