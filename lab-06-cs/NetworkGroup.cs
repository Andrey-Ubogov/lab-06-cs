using System.Collections.Generic;

namespace SmartHome
{
    // Группа устройств с Wi-Fi. Ограничение where T : IConnectable —
    // аналог std::derived_from<T, IConnectable> из C++.
    public class NetworkGroup<T> where T : IConnectable
    {
        private readonly List<T> _items = new();

        public string Name { get; }

        public NetworkGroup(string name) => Name = name;

        // ---- обычные методы ----

        public void Add(T item) => _items.Add(item);

        public int Count => _items.Count;

        // индексатор вместо operator[]
        public T this[int index] => _items[index];

        public void ConnectAll()
        {
            foreach (var item in _items)
            {
                item.ConnectToWiFi();
            }
        }

        public void DisconnectAll()
        {
            foreach (var item in _items)
            {
                item.DisconnectFromWiFi();
            }
        }

        // отдать все элементы и остаться пустой
        public List<T> ReleaseAll()
        {
            var released = new List<T>(_items);
            _items.Clear();
            return released;
        }

        // ---- обобщённый метод: свой параметр U, помимо T ----
        public void TakeAll<U>(NetworkGroup<U> other) where U : T
        {
            foreach (U item in other.ReleaseAll())
            {
                _items.Add(item);
            }
        }
    }
}
