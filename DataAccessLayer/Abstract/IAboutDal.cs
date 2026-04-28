using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IAboutDal:IRepository<About>
    {
        //CRUD
        //Type Name();
        List<About> List();

        void Insert(About p);

        void Update(About p);

        void Delete(About p);
    }
}
