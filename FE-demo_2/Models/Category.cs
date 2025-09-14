using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo2.Models
{
    public class Category
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<product> Products { get; set; }

       

    }
}
