using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class ReportListDto
    {
        //{"id":1,"reportName":"ReportName_1","requiredArguments":2,"companyId":1,"companyName":"Compnay1"}
        public int id { get; set; }
        public string reportName { get; set; }
        public int requiredArguments { get; set; }
        public int companyId { get; set; }
        public string companyName { get; set; }
    }
}
