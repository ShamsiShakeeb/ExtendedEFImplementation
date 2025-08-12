using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Model
{
    public class Log : IEntity
    {
        public int Id { get; set; }
        public string? Message { get; set; }
    }
}
