using GIP.Core.DataModels.Entities;
using GIP.Core.Repositories.Factories.Interfaces;

namespace GIP.Core.Repositories.Implementation
{
    public class OriginalSqlRepository : BaseSqlRepository<Original>, IOriginalSqlRepository
    {
        public OriginalSqlRepository(IConnectionStringFactory factory)
            : base("Originals", factory.Create("Pdf"))
        {
        }
    }
}
