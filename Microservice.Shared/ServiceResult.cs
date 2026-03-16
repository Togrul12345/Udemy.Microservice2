using MediatR;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using JsonIgnoreAttribute = System.Text.Json.Serialization.JsonIgnoreAttribute;
using JsonSerializer = System.Text.Json.JsonSerializer;
using ProblemDetails = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace Microservice.Shared
{
    public interface IService<T>:IRequest<ServiceResult<T>>;
    public interface IService:IRequest<ServiceResult>;
    
    public class ServiceResult
    {
        [JsonIgnore]
        public HttpStatusCode Status { get; set; }
        public ProblemDetails? Fail { get; set; }
        [JsonIgnore]
        public bool IsSuccess => Fail is null;
        [JsonIgnore]
        public bool IsFail => !IsSuccess;

        public static ServiceResult SuccessAsNoContent()
        {
            return new ServiceResult
            {
                Status = HttpStatusCode.NoContent
            };
        }
        public static ServiceResult ErrorAsNotFound()
        {
            return new ServiceResult
            {
                Status = HttpStatusCode.NotFound,
                Fail = new ProblemDetails
                {
                    Title = "Not Found",
                    Detail = "The requested resource was not found."
                }
            };
        }
       

        public static ServiceResult ErrorFromProblemDetails(ApiException exception)
        {
            if (string.IsNullOrEmpty(exception.Content))
            {
                return new ServiceResult()
                {
                    Status = exception.StatusCode,
                    Fail = new ProblemDetails()
                    {
                        Title = exception.Message,

                    }
                };
            }
            var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(exception.Content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return new ServiceResult()
            {
                Status = exception.StatusCode,
                Fail = problemDetails
            };
        }
        public static ServiceResult Error(ProblemDetails problemDetails, HttpStatusCode statusCode)
        {
            return new ServiceResult()
            {
                Status = statusCode,
                Fail = problemDetails
            };
        }
        public static ServiceResult Error(string title, string description, HttpStatusCode statusCode)
        {
            return new ServiceResult()
            {
                Status = statusCode,
                Fail = new ProblemDetails
                {
                    Title = title,
                    Detail = description,
                    Status = statusCode.GetHashCode()
                }
            };
        }
        public static ServiceResult Error(string title, HttpStatusCode statusCode)
        {
            return new ServiceResult()
            {
                Status = statusCode,
                Fail = new ProblemDetails
                {
                    Title = title,

                    Status = statusCode.GetHashCode()
                }
            };
        }
        public static ServiceResult ErrorFromValidation()
        {
            return new ServiceResult()
            {
                Status = HttpStatusCode.BadRequest,
                Fail = new ProblemDetails()
                {
                    Title = "Error occured in validation",
                    Detail = "Please check error properties for more details",
                    Status = HttpStatusCode.BadRequest.GetHashCode(),


                }

            };
        }
    }
    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; set; }
        [JsonIgnore]
        public string? UrlAsCreated { get; set; }
        //200
        public static ServiceResult<T> SuccessAsOk(T data)
        {
            return new ServiceResult<T>
            {
                Status = HttpStatusCode.OK,
                Data = data
            };
        }
        //201 created response header --location api/resource/id
        public static ServiceResult<T> SuccessAsCreated(T data, string url)
        {
            return new ServiceResult<T>
            {
                Status = HttpStatusCode.Created,
                Data = data,
                UrlAsCreated = url

            };
        }

        public static ServiceResult<T> ErrorFromProblemDetails(ApiException exception)
        {
            if (string.IsNullOrEmpty(exception.Content))
            {
                return new ServiceResult<T>()
                {
                    Status = exception.StatusCode,
                    Fail = new ProblemDetails()
                    {
                        Title = exception.Message,

                    }
                };
            }
            var problemDetails = JsonSerializer.Deserialize<ProblemDetails>(exception.Content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return new ServiceResult<T>()
            {
                Status = exception.StatusCode,
                Fail = problemDetails
            };
        }
        public static ServiceResult<T> Error(ProblemDetails problemDetails, HttpStatusCode statusCode)
        {
            return new ServiceResult<T>()
            {
                Status = statusCode,
                Fail = problemDetails
            };
        }
        public static ServiceResult<T> Error(string title,string description, HttpStatusCode statusCode)
        {
            return new ServiceResult<T>()
            {
                Status = statusCode,
                Fail = new ProblemDetails
                {
                    Title = title,
                    Detail = description,
                    Status = statusCode.GetHashCode()
                }
            };
        }
        public static ServiceResult<T> Error(string title, HttpStatusCode statusCode)
        {
            return new ServiceResult<T>()
            {
                Status = statusCode,
                Fail = new ProblemDetails
                {
                    Title = title,
                 
                    Status = statusCode.GetHashCode()
                }
            };
        }
        public static ServiceResult<T> ErrorFromValidation()
        {
            return new ServiceResult<T>()
            {
                Status = HttpStatusCode.BadRequest,
                Fail = new ProblemDetails()
                {
                    Title = "Error occured in validation",
                    Detail = "Please check error properties for more details",
                    Status = HttpStatusCode.BadRequest.GetHashCode(),
                    
                    
                }
               
            };
        }
    }
}
