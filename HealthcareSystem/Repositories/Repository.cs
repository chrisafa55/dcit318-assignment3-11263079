using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthcareSystem.Repositories
{
    public class Repository<T>
    {
        private readonly List<T> items = new();

        public void Add(T item) => items.Add(item);

        public List<T> GetAll() => items.ToList();

        // Return first match by predicate or null
        public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);

        // Remove first item matching predicate, return true if removed
        public bool Remove(Func<T, bool> predicate)
        {
            var item = items.FirstOrDefault(predicate);
            if (item == null) return false;
            return items.Remove(item);
        }
    }
}
