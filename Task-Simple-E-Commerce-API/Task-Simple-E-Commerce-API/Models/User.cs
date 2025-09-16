namespace Task_Simple_E_Commerce_API.Models
{
    public class User: IdentityUser
    {



        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}