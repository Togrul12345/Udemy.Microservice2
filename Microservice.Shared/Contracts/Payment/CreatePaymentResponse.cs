using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Microservice.Shared.Contracts.Payment
{
    public class CreatePaymentResponse
    {

      
        public Guid? PaymentId { get; set; }

   
        public bool Status { get; set; }

        
        public string? ErrorMessage { get; set; }
    }
}
