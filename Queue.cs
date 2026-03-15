namespace Masha
{
    public class Queue
    {

        private const int Capacity = 50;

        private string[] _array = new string[Capacity];

        private int _head;
        private int _tail;
        private int _size;

        public void Enqueue(string value)
        {
            if (_size == Capacity)
            {
                // this code is raising an exception about reaching queue limit
                throw new Exception("Queue overflowed");
            }

            _array[_tail] = value;
            _tail = (_tail+1)%Capacity;
            _size++;
        }

        public string Dequeue()
        {
            if (_tail == _head)
            {
                //you can also raise an exception here, but we're simple returning nothing
                return null;
            }
            
            var value = _array[_head];
            _head = (_head+1)%Capacity;
            _size--;
            return value;
        }

        public bool IsEmpty()
        {
            if (_size == 0)
            {
                return true;
            }

            return false; 
        }

        public void Show()
        {
            int h = _head;
            int t = _tail;
            while (h != t)
            {
                Console.Write(_array[h]);
                h = (h+1)%Capacity;
            }
        }
    }
}