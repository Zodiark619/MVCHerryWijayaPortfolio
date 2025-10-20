using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCModels
{
    public class Inventory
    {

        public int Id { get; set; }
        public int ItemId { get;set; }
        [ForeignKey("ItemId")]

        public Item Item { get; set; }
        public int Quantity { get; set; }   
        // FK (matches IdentityUser.Id type)
        public string UserId { get; set; }

        // Navigation property
        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }
    }
}
