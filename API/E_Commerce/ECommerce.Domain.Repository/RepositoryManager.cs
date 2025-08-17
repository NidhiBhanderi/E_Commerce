using ECommerce.Domain.Repository.Contract;
using ECommerce.Domain.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Repository
{
    public class RepositoryManager : IRepositoryManager
    {
        public RepositoryManager()
        {
        }

        IAuthenticationRepository? _authentication;

        public IAuthenticationRepository authentication
        {
            get
            {
                if (_authentication == null)
                {
                    _authentication = new AuthenticationRepository();
                }
                return _authentication;
            }
        }
    }
}
