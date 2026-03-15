namespace Masha
{
    using System;

    /// <summary>
    /// This is a simple implementation of a limited capacity stack.
    /// You can improve it by adding resizing or more additional methods
    /// </summary>
    public class Stack<T>
    {
        private const int Capacity = 50;

        private T[] _array = new T[Capacity];

        private int _pointer;

        public void Push(T value)
        {
            if (_pointer == _array.Length)
            {
                // this code is raising an exception about reaching stack limit
                throw new Exception("Stack overflowed");
            }

            _array[_pointer] = value;
            _pointer++;
        }

        public T Pull()
        {
            if (_pointer == 0)
            {
                //you can also raise an exception here, but we're simple returning nothing
                throw new Exception();
            }
            _pointer--;
            T value = _array[_pointer];
            return value;
        }

        public T Peak()
        {
            if (_pointer == 0)
            {
                //you can also raise an exception here, but we're simple returning nothing
                throw new Exception();
            }
            T value = _array[_pointer-1];
            return value;
        }

        public bool IsEmpty()
        {
            if (_pointer == 0)
            {
                return true;
            }

            return false;
        }
    }
}