using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microservice.Bus.Events
{
    public record class UploadCourseImgEvent(Guid courseId,string fileName);
    
}
