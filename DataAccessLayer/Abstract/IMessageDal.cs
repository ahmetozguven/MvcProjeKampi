using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Abstract
{
    public interface IMessageDal:IRepository<Message>
    {
        //CRUD
        //Type Name();
        List<Message> List();

        void Insert(Message p);

        void Update(Message p);

        void Delete(Message p);
    }
}
