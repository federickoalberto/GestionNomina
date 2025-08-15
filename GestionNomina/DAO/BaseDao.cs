using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionNomina.DAO
{
    public abstract class BaseDao<Entidad>
    {
        public abstract void Agregar(Entidad entidad);
    }
}
