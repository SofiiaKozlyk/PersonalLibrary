using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class Statistics
    {
        public int Id { get; set; }
        public int Count { get; set; }
        public Statistics(int id, int count)
        {
            Id = id;
            Count = count;
        }
    }
}
