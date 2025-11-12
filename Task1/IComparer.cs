using System.Collections;

namespace PracticeWork6
{
    // Порівняння за віком
    public class SortByAge : IComparer
    {
        public int Compare(object x, object y)
        {
            Journalist j1 = (Journalist)x;
            Journalist j2 = (Journalist)y;
            return j1.Age.CompareTo(j2.Age);
        }
    }

    // Порівняння за зарплатою
    public class SortBySalary : IComparer
    {
        public int Compare(object x, object y)
        {
            Journalist j1 = (Journalist)x;
            Journalist j2 = (Journalist)y;
            return j1.Salary.CompareTo(j2.Salary);
        }
    }
}
