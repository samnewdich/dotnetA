using System;
namespace Polym
{
    public class MethOload
    {
        public string Speak(string a, string b){
            return $"My name is {a} {b}";
        }

        public int Speak(int a, int b){
            return a + b;
        }

        public bool Speak(bool a, bool b){
            return a;
        }
    }
}