using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsterChef
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vote[] votes = new Vote[4];

            votes[0] = new Vote(1, 2, 3);  
            votes[1] = new Vote(2, 1, 3);
            votes[2] = new Vote(1, 3, 2);
            votes[3] = new Vote(1, 2, 4);

            TheWinner(votes);
        }
        public static void TheWinner(Vote[] votes)
        {
            int[] participants = new int[30];
            for(int i=0; i<participants.Length; i++)
            {
                participants[i] = 0;
            }
            int plus10 = 0;
            int plus6 = 0;
            int plus3 = 0;
            
            for (int i = 0; i < votes.Length; i++)
            {
                plus10 = votes[i].getFirst();
                plus6 = votes[i].getSecond();
                plus3 = votes[i].getThird();
                participants[plus10]+=10;
                participants[plus6]+=6;
                participants[plus3]+=3;
            }
            int max = participants[0];
            int maxIndex = 0;
            for(int i = 1; i < participants.Length; i++)
            {
                if(participants[i] > max)
                {
                    max = participants[i];
                    maxIndex = i;
                }
            }
            Console.WriteLine("the winner is participant number: "+maxIndex+1); ;
        }
    }
}
