using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using GIP.Core.DataModels;

namespace GIP.Core.Repositories
{
    public interface ISqlRepository<T> where T : class, IEntity
    {
        T PopulateRecord(SqlDataReader reader);
    }
}