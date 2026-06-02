using Capa.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Negocios
{
    public class ReportesBL
    {
        public DataTable ReporteTotales()
        {
            ReportesDAL dal = new ReportesDAL();
            return dal.ReporteTotales();
        }
    }
}
