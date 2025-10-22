using ClassTaskStructEnumParam.Models;
using System.Threading.Channels;
namespace ClassTaskStructEnumParam
    
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region DaysOfWeekSwitch
            int input = Convert.ToInt32(Console.ReadLine());

            switch (input)
            {
                case (int)DaysOfWeek.Sunday:
                    Console.WriteLine("bazar gunu");
                    break;
                case (int)DaysOfWeek.Monday:
                    Console.WriteLine("1ci gun");
                    break;
                case (int)DaysOfWeek.Tuesday:
                    Console.WriteLine("2ci gun");
                    break;
                case (int)DaysOfWeek.Wednesday:
                    Console.WriteLine("3-cu gun");
                    break;
                case (int)DaysOfWeek.Thursday:
                    Console.WriteLine("4-cu gun");
                    break;
                case (int)DaysOfWeek.Friday:
                    Console.WriteLine("5-ci gun");
                    break;
                case (int)DaysOfWeek.Saturday:
                    Console.WriteLine("6ci gun");
                    break;
                default:
                    Console.WriteLine("bele gun yoxdu qardas");
                    break;
            }
            #endregion

            #region StructStudent
            Student[] students = new Student[4];
            students[0] = new Student("baloglan", 85);
            students[1] = new Student("elovset", 92);
            students[2] = new Student("eflatun", 92);

            int highestGrade = students[0].Grade;
            for (int i = 1; i < students.Length; i++)
            {
                if (students[i].Grade > highestGrade)
                    highestGrade = students[i].Grade;
            }
            Console.WriteLine($"en cox bal alan: {highestGrade}");
            #endregion

            #region null
            int? a = null;
            int b = 50;
            int result = a ?? b;
            Console.WriteLine(result);
            #endregion

            #region params
           static void PrintNumbers(string auyes,params int[] numbers)
            {
                Console.WriteLine(auyes);
                foreach (var number in numbers)
                    
                {
                    Console.WriteLine(number);
                    
                }
                
            }
            PrintNumbers("salam eleykim",1, 2, 3, 4, 5);

            #endregion

            #region UpCast
            Sagird sagird1 = new();
            School sagird2 = sagird1;
            sagird2.GetInfo();

            #endregion
        }


    }
}
