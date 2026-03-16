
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
   
    
    public class ServiceResult
    {
       
        public ProblemDetails? Fail { get; set; }
        [JsonIgnore]
        public bool IsSuccess => Fail is null;
        [JsonIgnore]
        public bool IsFail => !IsSuccess;

        public static ServiceResult Success()
        {
            return new ServiceResult();
        }
        public static ServiceResult ErrorAsNotFound()
        {
            return new ServiceResult
            {
               
                Fail = new ProblemDetails
                {
                    Title = "Not Found",
                    Detail = "The requested resource was not found."
                }
            };
        }
       

      
      
        public static ServiceResult Error(string title, string description)
        {
            return new ServiceResult()
            {
                Fail = new ProblemDetails
                {
                    Title = title,
                    Detail = description,
                    
                }
            };
        }
        public static ServiceResult Error(string title)
        {
            return new ServiceResult()
            {
                
                Fail = new ProblemDetails
                {
                    Title = title,

                 
                }
            };
        }
     
    }
    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; set; }
       
        //200
        public static ServiceResult<T> SuccessAsOk(T data)
        {
            return new ServiceResult<T>
            {
              
                Data = data
            };
        }
        //201 created response header --location api/resource/id
        public static ServiceResult<T> Success(T data)
        {
            return new ServiceResult<T>
            {
               
                Data = data,
               

            };
        }

      
        public static ServiceResult<T> Error(ProblemDetails problemDetails)
        {
            return new ServiceResult<T>()
            {
                
                Fail = problemDetails
            };
        }
        public static ServiceResult<T> Error(string title,string description)
        {
            return new ServiceResult<T>()
            {
                
                Fail = new ProblemDetails
                {
                    Title = title,
                    Detail = description,
                 
                }
            };
        }
        public static ServiceResult<T> Error(string title)
        {
            return new ServiceResult<T>()
            {
               
                Fail = new ProblemDetails
                {
                    Title = title,
                 
                   
                }
            };
        }
     
    }
}
