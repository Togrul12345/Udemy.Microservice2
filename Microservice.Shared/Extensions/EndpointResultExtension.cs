

using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace Microservice.Shared.Extensions
{
    public static class EndpointResultExtension
    {
        public static IResult ToResult<T>(this ServiceResult<T> serviceResult)
        {
            return serviceResult.Status switch
            {
                HttpStatusCode.OK => Results.Ok(serviceResult.Data),
                HttpStatusCode.Created => Results.Created(serviceResult.UrlAsCreated, serviceResult.Data),
                HttpStatusCode.NotFound => Results.NotFound(serviceResult.Fail!),
                _ => Results.Problem(serviceResult.Fail!)
            };
        }
        public static IResult ToResult(this ServiceResult serviceResult)
        {
            return serviceResult.Status switch
            {
                HttpStatusCode.NoContent => Results.NoContent(),

                HttpStatusCode.NotFound => Results.NotFound(serviceResult.Fail!),
                _ => Results.Problem(serviceResult.Fail!)
            };
        }
    }
}
