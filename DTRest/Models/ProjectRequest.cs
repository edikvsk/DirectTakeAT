using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTRest.Models
{
    internal class ProjectRequest
    {
        public ProjectRequest(string _path)
        {
            Path = _path;
        }
        public string Path { get; set; }
    }
}
