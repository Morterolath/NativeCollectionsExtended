using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace ManagedCollectionsExtended
{
    public class ComputeBufferResizable
    {
        internal ComputeBuffer m_Buffer;
        internal ComputeBufferType Type;
        internal ComputeBufferMode Usage;
        public ComputeBuffer Buffer => m_Buffer;
        public ComputeBufferResizable(int size, int stride, ComputeBufferType type = ComputeBufferType.Default,
            ComputeBufferMode usage = ComputeBufferMode.Immutable)
        {
            m_Buffer = new ComputeBuffer(size, stride, type, usage);
            Type = type;
            Usage = usage;
        }

        public void GrowToFit(int size)
        {
            if (m_Buffer.count >= size)
                return;

            int stride = m_Buffer.stride;

            m_Buffer.Release();
            m_Buffer = new ComputeBuffer(math.ceilpow2(size), stride, Type, Usage);
        }
        public void Release()
        {
            m_Buffer.Release();
        }
    }
    public class GraphicsBufferResizable
    {
        internal GraphicsBuffer m_Buffer;

        public GraphicsBuffer Buffer => m_Buffer;
        public GraphicsBufferResizable(GraphicsBuffer.Target target, int count, int stride)
        {
            m_Buffer = new GraphicsBuffer(target, count, stride);
        }

        public GraphicsBufferResizable(GraphicsBuffer.Target target, GraphicsBuffer.UsageFlags usageFlags, int count, int stride)
        {
            m_Buffer = new GraphicsBuffer(target, usageFlags, count, stride);
        }

        public void GrowToFit(int size)
        {
            if (m_Buffer.count >= size)
                return;

            int stride = m_Buffer.stride;
            GraphicsBuffer.Target target = m_Buffer.target;
            m_Buffer.Release();
            m_Buffer = new GraphicsBuffer(target, math.ceilpow2(size), stride);
        }
        public void Release()
        {
            m_Buffer.Release();
        }
    }
}
