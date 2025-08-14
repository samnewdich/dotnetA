using System;
namespace Nd
{
    public interface INewdich<T>
    {
        public T Learn(T item);
    }
}