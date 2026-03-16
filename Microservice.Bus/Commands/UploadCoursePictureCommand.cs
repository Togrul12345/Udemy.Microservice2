using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservice.Bus.Commands
{
    public record UploadCoursePictureCommand(Guid CourseId, byte[] picture,string fileName);
    
   

}
