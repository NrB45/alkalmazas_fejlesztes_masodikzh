using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using winforms_zh_gyak.Model;

namespace winforms_zh_gyak.DAO
{
    public interface InterfaceDao
    {
         bool AddAllat(Allat allat);

         bool ModifyAllat(Allat allat);

         IEnumerable<Allat> GetAllatok();

         Allat GetAllat(int allatId);

    }
}
