using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Microservice.Shared.Services
{
    public class IdentityService(IHttpContextAccessor accessor) : IIdentityService
    {
        public Guid GetUserId
        {
            get
            {
                if (!accessor.HttpContext!.User.Identity!.IsAuthenticated)
                {
                    throw new UnauthorizedAccessException();
                }
                return Guid.Parse(accessor.HttpContext!.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.NameIdentifier)?.Value ?? string.Empty);
            }
        }

        public string GetUserName
        {

            get
            {
                if (!accessor.HttpContext!.User.Identity!.IsAuthenticated)
                {
                    throw new UnauthorizedAccessException();
                }
                return accessor.HttpContext!.User.Identity!.Name!;
            }
        }

        public List<string> Roles
        {
            get
            {
                if (!accessor.HttpContext!.User.Identity!.IsAuthenticated)
                {
                    throw new UnauthorizedAccessException();

                }
                return accessor.HttpContext.User.Claims.Where(a => a.Type == ClaimTypes.Role).Select(a => a.Value).ToList();
            }
        }
    }
}
