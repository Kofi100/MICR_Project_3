using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLogic
{
    public static class DataAccessRegistration
    {
        public static void RegisterType() 
        {
            typeof(Status).Assembly.CreateTypeMapsFromAssembly();
        }
    }
}
