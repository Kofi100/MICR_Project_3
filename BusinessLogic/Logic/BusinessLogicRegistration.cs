using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class BusinessLogicRegistration
    {
        public static void RegisterBusinessLogic(this IServiceCollection services)
        {
            services.AddTransient<IMicrLogic, MicrLogic>();
        }
    }
}
