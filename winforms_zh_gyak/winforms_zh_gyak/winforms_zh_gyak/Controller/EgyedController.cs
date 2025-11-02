using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using winforms_zh_gyak.DAO;
using winforms_zh_gyak.Model;

namespace winforms_zh_gyak.Controller
{
    public class EgyedController
    {
        private readonly InterfaceDao dao;
        //konstruktor
        public EgyedController(InterfaceDao allatDao)
        {
            dao = allatDao;
        }

        public bool AddAllat(Allat allat)
        {
            return dao.AddAllat(allat);
        }

        public IEnumerable<Allat> GetAllatok()
        {
            return dao.GetAllatok();
        }

        public Allat GetAllat(int allatId)
        {
            return dao.GetAllat(allatId);
        }

        public bool ModifyAllat(Allat allat)
        {
            return dao.ModifyAllat(allat);
        }


    }
}
