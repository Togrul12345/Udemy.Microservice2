using System.Reflection.Metadata.Ecma335;

namespace UdemyMicroservice.Web.Options
{
    public class IdentityOption
    {
        public IdentityOptionItem Admin { get; set; }
        public IdentityOptionItem Web { get; set; }
        public string Address { get; set; } = null!;
        public string BaseAddress { get; set; } = null!;
    }
    public class IdentityOptionItem
    {
       
        public string ClientId { get; set; } = null!;
        public string ClientSecret { get; set; } = null!;
    }
}
