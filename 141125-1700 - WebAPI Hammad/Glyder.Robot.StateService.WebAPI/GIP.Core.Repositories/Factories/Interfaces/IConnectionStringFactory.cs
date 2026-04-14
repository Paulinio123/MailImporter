using System;
using System.Collections.Generic;
using System.Text;

namespace GIP.Core.Repositories.Factories.Interfaces
{
    public interface IConnectionStringFactory
    {
        string Create(string name = "Default");
    }
}
