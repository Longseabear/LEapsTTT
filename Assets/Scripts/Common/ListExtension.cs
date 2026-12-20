using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace TTT.Common
{
    public static class ListExtensions
    {
        /// <summary>
        /// Shuffles the elements of the list in place.
        /// </summary>
        public static void Shuffle<T>(this IList<T> list, int seed)
        {
            var random = new Random(seed);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1); // Get random index
                                               // Swap elements
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}