using POS.Models;

namespace POS.ViewModels
{
    public class StaffViewModel
    {
        public Staff Staff { get; set; }
        public List<Roles> RolesDropdown { get; set; }
    }

}