using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11kszavazatok
{
    internal class FileManager
    {
        public static List<Partys> ReadFile(string fileName)
        {
            List<Partys> list = new List<Partys>();
            try
            {
                foreach (string line in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                {
                    string[] temp =  line.Split(';');
                    if(temp.Length == 3)
                    {
                        list.Add(new Partys(line.Split(';')));
                    }

                }
                return list;
            }
            catch (Exception error)
            {

                Console.WriteLine(error.Message);
                return null;
            }
            
        }
    }
}
