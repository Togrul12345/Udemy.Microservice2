using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservice.Bus
{
    public class BusOption
    {
        public required string HostAddress { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required int Port { get; set; }
    }
}
