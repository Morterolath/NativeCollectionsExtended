using System;
using System.Collections.Generic;
using System.Text;
using Unity.Collections;

namespace NativeCollectionsExtended
{
    public struct NativeListAppendOnly<T>
        where T : unmanaged
    {
        internal NativeList<T> List;

        public NativeListAppendOnly(NativeList<T> list)
        {
            List = list;
        }
        public void Add(T value)
        {
            List.Add(value);
        }
        public void AddNoResize(T value)
        {
            List.AddNoResize(value);
        }
        public void AddRange(NativeArray<T> range)
        {
            List.AddRange(range);
        }
        public void AddReplicate(T value, int count)
        {
            List.AddReplicate(value, count);
        }
    }
}
