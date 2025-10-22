using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTaskStructEnumParam.Models
{
    public abstract class Teacher : School
    {
        public override void GetInfo()
        {
            Console.WriteLine("Bu insan muellimdi");
        }
    }
}
