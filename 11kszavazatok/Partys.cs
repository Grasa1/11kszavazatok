using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11kszavazatok
{
    public  class Partys
    {
        //name, voteCount, president
        public string Name { get; private set; }
        public int VoteCount { get; set; }
        public string President { get; private set; }
        public Partys(string[] data)
        {
            Name = data[0];
            VoteCount = int.Parse(data[1]);
            President = data[2];
        }
        public Partys(string Name, int voteCount, string President) 
        {
            this.Name = Name;
            this.VoteCount = VoteCount;
            this.President = President;
        }
        public Partys()
        {
        }
        public override string ToString()
        {
            return $"A neve: {Name} | szavazatok: {VoteCount} | elnöke: {President}";
        }
        public int AddVotes(int count)
        {
            if(count < 0)
            {
                return VoteCount;
            }
            VoteCount += count;
            return VoteCount;
        }

    }
}
