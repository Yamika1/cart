using Microsoft.AspNetCore.Identity;

namespace LOGINtutorial.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }    
    }
}
