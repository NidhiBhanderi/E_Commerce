using ECommerce.Application.Services.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class ServiceManager : IServiceManager
    {
        public ServiceManager()
        {
        }

        IAuthenticationService? _authenticationService;

        public IAuthenticationService authenticationService
        {
            get
            {
                if (_authenticationService == null)
                {
                    _authenticationService = new AuthenticationService();
                }
                return _authenticationService;

            }
        }
    }
}
