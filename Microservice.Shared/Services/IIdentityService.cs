using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservice.Shared.Services
{
    public interface IIdentityService
    {
        public Guid GetUserId { get; }
        public string GetUserName { get;  }
        public List<string> Roles { get;  }
    }
}
