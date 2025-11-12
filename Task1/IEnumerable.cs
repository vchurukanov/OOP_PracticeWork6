using System;
using System.Collections;
using System.Collections.Generic;

namespace PracticeWork6
{
    public class Journalists : IEnumerable<Journalist>
    {
        private Journalist[] list;
        private int count;

        public Journalists(int size)
        {
            list = new Journalist[size];
            count = 0;
        }

        public void Add(Journalist j)
        {
            if (count < list.Length)
            {
                list[count] = j;
                count++;
            }
        }

        public void SortBySalary()
        {
            Array.Sort(list, new SortBySalary());
        }

        // ТЕПЕР — узагальнений варіант
        public IEnumerator<Journalist> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
            {
                yield return list[i];
            }
        }

        // Для сумісності з неузагальненими foreach
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

