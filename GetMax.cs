using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesEvents
{
    public static class CollectionExtensions
    {
        public static T GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber) where T : class
        {
            //проверяем
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            if (convertToNumber == null)
                throw new ArgumentNullException(nameof(convertToNumber));

            T maxElement = null;
            var maxValue = float.MinValue;
            var hasElements = false;

            foreach (var item in collection)
            {
                if (item == null) continue;

                var value = convertToNumber(item);
                if (!hasElements || value > maxValue)
                {
                    maxValue = value;
                    maxElement = item;
                    hasElements = true;
                }
            }

            if (!hasElements)
                throw new InvalidOperationException("Коллекция не содержит элементов");

            return maxElement;
        }
    }
}
