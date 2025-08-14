using System;
using Nd;
namespace Gd
{
    public class Gudmerc : INewdich<string>
    {
        public Gudmerc(){
        }

        public string Learn(string item){
            return $"{item}";
        }
    }

    public class Domfac : INewdich<int>
    {
        public int Learn(int item){
            return item;
        }
    }
}