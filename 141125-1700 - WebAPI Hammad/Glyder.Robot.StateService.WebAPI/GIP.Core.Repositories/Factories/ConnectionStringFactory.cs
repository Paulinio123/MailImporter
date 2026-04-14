using GIP.Core.Repositories.Factories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace GIP.Core.Repositories.Factories
{
    public class ConnectionStringFactory : IConnectionStringFactory
    {
        private readonly IConfiguration configuration;

        public ConnectionStringFactory(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public string Create(string name)
        {
            return configuration.GetConnectionString(name);
        }
    }
}
