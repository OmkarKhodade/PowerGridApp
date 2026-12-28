
using Microsoft.AspNetCore.Identity;

namespace PowerGridApp.Components
{
      public class Users : IdentityUser
       {
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
       }
}
