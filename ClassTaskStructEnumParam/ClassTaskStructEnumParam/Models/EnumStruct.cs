using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassTaskStructEnumParam.Models
{
    
   public enum DaysOfWeek
    {
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    }
    public struct Student
    {
        public string Name;
        public int Grade;

        public Student(string name, int grade)
        {
            Name = name;
            Grade = grade;
        }
    }

}
