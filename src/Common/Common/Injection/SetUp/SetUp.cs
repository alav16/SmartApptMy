using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Logging;
using Common.Logging.Implementation;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Injection.SetUp
{
    public static class SetUp
    {
        public static void AddCommonLayer(this IServiceCollection services)
        {

            services.AddScoped(typeof(ILoggerService<>), typeof(LoggerService<>));

        }
    }
}
