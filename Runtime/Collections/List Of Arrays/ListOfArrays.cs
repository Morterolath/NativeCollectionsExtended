using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.UIElements;

namespace NativeCollectionsExtended
{
    public struct ListOfArrays<T> where T : unmanaged
    {
        public struct Array
        {
            internal NativeArray<ArrayPointer> _arrayPointers;
            internal NativeArray<T> _arrayData;

            internal Array(NativeArray<ArrayPointer> arrayPointers, NativeArray<T> arrayData)
            {
                _arrayPointers = arrayPointers;
                _arrayData = arrayData;
            }
            public bool IsCreated => _arrayPointers.IsCreated;
            public int Count
            {
                get
                {
                    return _arrayPointers.Length;
                }
            }
            public NativeSlice<T> this[int arrayIndex]
            {
                get
                {
                    ArrayPointer ap = _arrayPointers[arrayIndex];
                    return _arrayData.Slice(ap.Start, ap.Length);
                }
            }
            public T this[int arrayIndex, int elementIndex]
            {
                set
                {
#if NATIVE_COLLECTIONS_EXTENDED_DEBUG
                    SafetyCheckHelper.CheckElementIndex(in this, arrayIndex, elementIndex);
#endif
                    ArrayPointer ap = _arrayPointers[arrayIndex];
                    _arrayData[ap.Start + elementIndex] = value;
                }
                get
                {
#if NATIVE_COLLECTIONS_EXTENDED_DEBUG
                    SafetyCheckHelper.CheckElementIndex(in this, arrayIndex, elementIndex);
#endif
                    ArrayPointer ap = _arrayPointers[arrayIndex];
                    return _arrayData[ap.Start + elementIndex];
                }
            }
            public int ArrayLength(int arrayIndex)
            {
                return _arrayPointers[arrayIndex].Length;
            }
            public void ReinitilizeAll()
            {
                for (int i = 0; i < _arrayData.Length; i++) _arrayData[i] = default;
            }
        }
        public struct ReadOnly
        {
            internal NativeArray<ArrayPointer> _arrayPointers;
            internal NativeArray<T> _arrayData;

            internal ReadOnly(NativeArray<ArrayPointer> arrayPointers, NativeArray<T> arrayData)
            {
                _arrayPointers = arrayPointers;
                _arrayData = arrayData;
            }
            public bool IsCreated => _arrayPointers.IsCreated;
            public int Count
            {
                get
                {
                    return _arrayPointers.Length;
                }
            }
            public NativeSliceReadOnly<T> this[int arrayIndex]
            {
                get
                {
                    ArrayPointer ap = _arrayPointers[arrayIndex];
                    return new NativeSliceReadOnly<T>(_arrayData.Slice(ap.Start, ap.Length));
                }
            }
            public T this[int arrayIndex, int elementIndex]
            {
                get
                {
#if NATIVE_COLLECTIONS_EXTENDED_DEBUG
                    SafetyCheckHelper.CheckElementIndex(in this, arrayIndex, elementIndex);
#endif
                    return _arrayData[_arrayPointers[arrayIndex].Start + elementIndex];
                }
            }
            public int ArrayLength(int arrayIndex)
            {
                return _arrayPointers[arrayIndex].Length;
            }
        }
        public struct ParallelWriter
        {
            internal NativeArray<ArrayPointer> _arrayPointers;
            [NativeDisableParallelForRestriction] internal NativeArray<T> _arrayData;

            internal ParallelWriter(NativeArray<ArrayPointer> arrayPointers, NativeArray<T> arrayData)
            {
                _arrayPointers = arrayPointers;
                _arrayData = arrayData;
            }
            public int Count
            {
                get
                {
                    return _arrayPointers.Length;
                }
            }
            public NativeSlice<T> this[int index]
            {
                get
                {
                    ArrayPointer ap = _arrayPointers[index];
                    return _arrayData.Slice(ap.Start, ap.Length);
                }
            }
        }
        public struct ArrayPointer
        {
            internal int Start;
            internal int Length;
        }
        internal NativeList<ArrayPointer> _arrayPointers;
        internal NativeList<T> _arrayData;

        public ListOfArrays(Allocator allocator)
        {
            _arrayPointers = new NativeList<ArrayPointer>(allocator);
            _arrayData = new NativeList<T>(allocator);
        }
        public void Dispose()
        {
            _arrayPointers.Dispose();
            _arrayData.Dispose();
        }
        public int Count
        {
            get
            {
                return _arrayPointers.Length;
            }
        }
        public bool IsCreated => _arrayData.IsCreated;
        public NativeSlice<T> this[int arrayIndex]
        {
            get
            {
                ArrayPointer ap = _arrayPointers[arrayIndex];
                return _arrayData.AsArray().Slice(ap.Start, ap.Length);
            }
        }
        public T this[int arrayIndex, int elementIndex]
        {
            set
            {
#if NATIVE_COLLECTIONS_EXTENDED_DEBUG
                SafetyCheckHelper.CheckElementIndex(in this, arrayIndex, elementIndex);
#endif
                ArrayPointer ap = _arrayPointers[arrayIndex];
                _arrayData[ap.Start + elementIndex] = value;
            }
            get
            {
#if NATIVE_COLLECTIONS_EXTENDED_DEBUG
                SafetyCheckHelper.CheckElementIndex(in this, arrayIndex, elementIndex);
#endif
                ArrayPointer ap = _arrayPointers[arrayIndex];
                return _arrayData[ap.Start + elementIndex];
            }
        }
        public void Clear()
        {
            _arrayPointers.Clear();
            _arrayData.Clear();
        }
        public void AddArray(int length)
        {
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);
            for (int i = oldDataLength; i < newDataLength; i++) _arrayData[i] = default;

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });
        }
        public void AddArray(int length, T defaultValue)
        {
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);
            for (int i = oldDataLength; i < newDataLength; i++) _arrayData[i] = defaultValue;

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });
        }
        public void AddArray(List<T> copyFrom)
        {
            int length = copyFrom.Count;
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });

            NativeSlice<T> slice = _arrayData.AsArray().Slice(oldDataLength, length);
            for (int i = 0; i  < copyFrom.Count; i++)
                slice[i] = copyFrom[i];
        }
        public void AddArray(T[] copyFrom)
        {
            int length = copyFrom.Length;
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });

            NativeSlice<T> slice = _arrayData.AsArray().Slice(oldDataLength, length);
            slice.CopyFrom(copyFrom);
        }
        public void AddArray(NativeSlice<T> copyFrom)
        {
            int length = copyFrom.Length;
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });

            NativeSlice<T> slice = _arrayData.AsArray().Slice(oldDataLength, length);
            slice.CopyFrom(copyFrom);
        }
        public void AddArray(NativeSliceReadOnly<T> copyFrom)
        {
            int length = copyFrom.Length;
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });

            NativeSlice<T> slice = _arrayData.AsArray().Slice(oldDataLength, length);
            copyFrom.CopyTo(slice);
        }
        public void AddArray<E>(E copyFrom)
            where E : IIndexable<T>, INativeList<T>
        {
            int length = copyFrom.Length;
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });

            NativeSlice<T> slice = _arrayData.AsArray().Slice(oldDataLength, length);
            for (int i = 0; i < copyFrom.Length; i++)
                slice[i] = copyFrom[i];
        }
        public void AddArrayUnitialized(int length)
        {
            int oldDataLength = _arrayData.Length;
            int newDataLength = oldDataLength + length;
            _arrayData.ResizeUninitialized(newDataLength);

            _arrayPointers.Add(new ArrayPointer { Start = oldDataLength, Length = length });
        }
        public Array AsArray()
        {
            return new Array(_arrayPointers.AsArray(), _arrayData.AsArray());
        }
        public Array AsDeferredJobArray()
        {
            return new Array(_arrayPointers.AsDeferredJobArray(), _arrayData.AsDeferredJobArray());
        }
        public ParallelWriter AsParallelWriter()
        {
            return new ParallelWriter(_arrayPointers.AsArray(), _arrayData.AsArray());
        }
        public ParallelWriter AsDeferredJobParallelWriter()
        {
            return new ParallelWriter(_arrayPointers.AsDeferredJobArray(), _arrayData.AsDeferredJobArray());
        }
        public ReadOnly AsReadOnly()
        {
            return new ReadOnly(_arrayPointers.AsArray(), _arrayData.AsArray());
        }
        public ReadOnly AsDeferredJobArrayReadOnly()
        {
            return new ReadOnly(_arrayPointers.AsDeferredJobArray(), _arrayData.AsDeferredJobArray());
        }
        public void ReinitilizeAll()
        {
            NativeArray<T> arrayData = _arrayData.AsArray();
            for (int i = 0; i < arrayData.Length; i++) arrayData[i] = default;
        }
        public void Reinitilize(int arrayIndex)
        {
            ArrayPointer ptr = _arrayPointers[arrayIndex];
            for (int i = ptr.Start; i < ptr.Start + ptr.Length; i++) _arrayData[i] = default;
        }
        public void Reinitilize(int arrayIndex, T defaultValue)
        {
            ArrayPointer ptr = _arrayPointers[arrayIndex];
            for (int i = ptr.Start; i < ptr.Start + ptr.Length; i++) _arrayData[i] = defaultValue;
        }

#if NATIVE_COLLECTIONS_EXTENDED_DEBUG
        struct SafetyCheckHelper
        {
            internal static void CheckElementIndex(in ListOfArrays<T> listOfArrays, int arrayIndex, int elementIndex)
            {
                if (listOfArrays._arrayPointers[arrayIndex].Length <= elementIndex)
                    throw new System.Exception("Element index out of bounds");
            }
            internal static void CheckElementIndex(in ListOfArrays<T>.ReadOnly listOfArrays, int arrayIndex, int elementIndex)
            {
                if (listOfArrays._arrayPointers[arrayIndex].Length <= elementIndex)
                    throw new System.Exception("Element index out of bounds");
            }
            internal static void CheckElementIndex(in ListOfArrays<T>.Array listOfArrays, int arrayIndex, int elementIndex)
            {
                if (listOfArrays._arrayPointers[arrayIndex].Length <= elementIndex)
                    throw new System.Exception("Element index out of bounds");
            }
        }
#endif
    }
    public static class ListOfArraysLowLevelHelper
    {
        public static int2 GetArrayStartLength<T>(ListOfArrays<T> listOfArrays, int arrayIndex)
            where T : unmanaged
        {
            ListOfArrays<T>.ArrayPointer ptr = listOfArrays._arrayPointers[arrayIndex];
            return new int2(ptr.Start, ptr.Length);
        }
        public static int2 GetArrayStartLength<T>(ListOfArrays<T>.ReadOnly listOfArrays, int arrayIndex)
            where T : unmanaged
        {
            ListOfArrays<T>.ArrayPointer ptr = listOfArrays._arrayPointers[arrayIndex];
            return new int2(ptr.Start, ptr.Length);
        }
        public static int2 GetArrayStartLength<T>(ListOfArrays<T>.Array listOfArrays, int arrayIndex)
            where T : unmanaged
        {
            ListOfArrays<T>.ArrayPointer ptr = listOfArrays._arrayPointers[arrayIndex];
            return new int2(ptr.Start, ptr.Length);
        }
        public static void GetArrayRaw<T>(ListOfArrays<T> listOfArrays, int arrayIndex, out NativeArray<T> dataBuffer, out int arrayStart, out int arrayLength)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData.AsArray();
            ListOfArrays<T>.ArrayPointer arrPtr = listOfArrays._arrayPointers[arrayIndex];
            arrayStart = arrPtr.Start;
            arrayLength = arrPtr.Length;
        }
        public static void GetArrayRaw<T>(ListOfArrays<T>.Array listOfArrays, int arrayIndex, out NativeArray<T> dataBuffer, out int arrayStart, out int arrayLength)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData;
            ListOfArrays<T>.ArrayPointer arrPtr = listOfArrays._arrayPointers[arrayIndex];
            arrayStart = arrPtr.Start;
            arrayLength = arrPtr.Length;
        }
        public static void GetArrayRaw<T>(ListOfArrays<T>.ReadOnly listOfArrays, int arrayIndex, out NativeArray<T> dataBuffer, out int arrayStart, out int arrayLength)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData;
            ListOfArrays<T>.ArrayPointer arrPtr = listOfArrays._arrayPointers[arrayIndex];
            arrayStart = arrPtr.Start;
            arrayLength = arrPtr.Length;
        }
        public static void GetDeferredArrayRaw<T>(ListOfArrays<T> listOfArrays, int arrayIndex, out NativeArray<T> dataBuffer, out int arrayStart, out int arrayLength)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData.AsDeferredJobArray();
            ListOfArrays<T>.ArrayPointer arrPtr = listOfArrays._arrayPointers[arrayIndex];
            arrayStart = arrPtr.Start;
            arrayLength = arrPtr.Length;
        }
        public static void GetArrayRaw<T>(ListOfArrays<T> listOfArrays, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData.AsArray();
        }
        public static void GetArrayRaw<T>(ListOfArrays<T>.Array listOfArrays, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData;
        }
        public static void GetArrayRaw<T>(ListOfArrays<T>.ReadOnly listOfArrays, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData;
        }
        public static void GetArrayRaw_UsedSubarray<T>(ListOfArrays<T> listOfArrays, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            int length = GetUsedLengthOfRawArray_Internal(listOfArrays._arrayPointers);
            dataBuffer = listOfArrays._arrayData.AsArray().GetSubArray(0, length);
        }
        public static void GetArrayRaw_UsedSubarray<T>(ListOfArrays<T>.Array listOfArrays, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            int length = GetUsedLengthOfRawArray_Internal(listOfArrays._arrayPointers);
            dataBuffer = listOfArrays._arrayData.GetSubArray(0, length);
        }
        public static void GetArrayRaw_UsedSubarray<T>(ListOfArrays<T>.ReadOnly listOfArrays, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            int length = GetUsedLengthOfRawArray_Internal(listOfArrays._arrayPointers);
            dataBuffer = listOfArrays._arrayData.GetSubArray(0, length);
        }
        public static void GetDeferredArrayRaw<T>(ListOfArrays<T> listOfArrays, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            dataBuffer = listOfArrays._arrayData.AsDeferredJobArray();
        }
        public static void GetArrayRawWithSlices<T>(ListOfArrays<T> listOfArrays, NativeArray<SlicePtr> slicePtrs, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            CopyToSlicePtrsBuffer(listOfArrays._arrayPointers.AsArray(), slicePtrs);
            dataBuffer = listOfArrays._arrayData.AsArray();
        }
        public static void GetArrayRawWithSlices<T>(ListOfArrays<T>.Array listOfArrays, NativeArray<SlicePtr> slicePtrs, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            CopyToSlicePtrsBuffer(listOfArrays._arrayPointers, slicePtrs);
            dataBuffer = listOfArrays._arrayData;
        }
        public static void GetArrayRawWithSlices<T>(ListOfArrays<T>.ReadOnly listOfArrays, NativeArray<SlicePtr> slicePtrs, out NativeArray<T> dataBuffer)
            where T : unmanaged
        {
            CopyToSlicePtrsBuffer(listOfArrays._arrayPointers, slicePtrs);
            dataBuffer = listOfArrays._arrayData;
        }
        public static int GetUsedLengthOfRawArray<T>(ListOfArrays<T> listOfArrays)
            where T : unmanaged
        {
            return GetUsedLengthOfRawArray_Internal(listOfArrays._arrayPointers);
        }
        public static int GetUsedLengthOfRawArray<T>(ListOfArrays<T>.Array listOfArrays)
            where T : unmanaged
        {
            return GetUsedLengthOfRawArray_Internal(listOfArrays._arrayPointers);
        }
        public static int GetUsedLengthOfRawArray<T>(ListOfArrays<T>.ReadOnly listOfArrays)
            where T : unmanaged
        {
            return GetUsedLengthOfRawArray_Internal(listOfArrays._arrayPointers);
        }

        static int GetUsedLengthOfRawArray_Internal<T>(NativeList<ListOfArrays<T>.ArrayPointer> arrayPointers)
            where T : unmanaged
        {
            int arrayCnt = arrayPointers.Length;
            if (arrayCnt == 0)
                return 0;
            ListOfArrays<T>.ArrayPointer ptr = arrayPointers[arrayCnt - 1];
            return ptr.Start + ptr.Length;
        }

        static int GetUsedLengthOfRawArray_Internal<T>(NativeArray<ListOfArrays<T>.ArrayPointer> arrayPointers)
            where T : unmanaged
        {
            int arrayCnt = arrayPointers.Length;
            if (arrayCnt == 0)
                return 0;
            ListOfArrays<T>.ArrayPointer ptr = arrayPointers[arrayCnt - 1];
            return ptr.Start + ptr.Length;
        }

        static void CopyToSlicePtrsBuffer<T>(NativeArray<ListOfArrays<T>.ArrayPointer> arrayPtrs, NativeArray<SlicePtr> slicePtrs)
            where T : unmanaged
        {
            for(int i = 0; i < arrayPtrs.Length; i++)
            {
                ListOfArrays<T>.ArrayPointer ptr = arrayPtrs[i];
                slicePtrs[i] = new SlicePtr
                {
                    Start = ptr.Start,
                    Length = ptr.Length
                };
            }
        }
        public static class Unsafe
        {
            public static void GetArrayRawWithSlices<T>(ListOfArrays<T> listOfArrays, out NativeArrayReadOnly<SlicePtr> slicePtrs, out NativeArray<T> dataBuffer)
                where T : unmanaged
            {
                slicePtrs = new NativeArrayReadOnly<SlicePtr>(listOfArrays._arrayPointers.AsArray().Reinterpret<SlicePtr>());
                dataBuffer = listOfArrays._arrayData.AsArray();
            }
            public static void GetArrayRawWithSlices<T>(ListOfArrays<T>.Array listOfArrays, out NativeArrayReadOnly<SlicePtr> slicePtrs, out NativeArray<T> dataBuffer)
                where T : unmanaged
            {
                slicePtrs = new NativeArrayReadOnly<SlicePtr>(listOfArrays._arrayPointers.Reinterpret<SlicePtr>());
                dataBuffer = listOfArrays._arrayData;
            }
            public static void GetArrayRawWithSlices<T>(ListOfArrays<T>.ReadOnly listOfArrays, out NativeArrayReadOnly<SlicePtr> slicePtrs, out NativeArray<T> dataBuffer)
                where T : unmanaged
            {
                slicePtrs = new NativeArrayReadOnly<SlicePtr>(listOfArrays._arrayPointers.Reinterpret<SlicePtr>());
                dataBuffer = listOfArrays._arrayData;
            }
            public static NativeList<ListOfArrays<T>.ArrayPointer> GetInternalArrayPointers<T>(ListOfArrays<T> listOfArrays)
                where T : unmanaged
            {
                return listOfArrays._arrayPointers;
            }
        }
    }
}