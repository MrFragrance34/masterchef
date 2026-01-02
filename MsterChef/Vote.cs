using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsterChef
{
    internal class Vote
    {
        int first;
        int second;
        int third;
        public Vote(int first, int second, int third)
        {
            this.first = first;
            this.second = second;
            this.third = third;
        }
        public int getFirst() { return first; }
        public int getSecond() { return second; }   
        public int getThird() { return third; }
    }
}
