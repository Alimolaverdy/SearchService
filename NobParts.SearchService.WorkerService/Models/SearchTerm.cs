using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NobParts.SearchService.WorkerService.Models
{
    public class SearchTerm
    {
        public string Term { get; set; }
        public int Count { get; set; }
        public DateTime LastSearchedAt { get; set; }
    }

}
