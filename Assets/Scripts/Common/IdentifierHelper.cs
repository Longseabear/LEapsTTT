using System;
using System.Collections;
using TTT.Measures;
using TTT.Node;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

namespace TTT.Common
{
    public static class IdentifierHelper 
    {
        // Temperal hash (보장 단위: Measure)
        public static long GetIdentifierUsingHash(Measure measure, string Tag)
        {
            return ((long)measure.GetHashCode() << 32) | (long)Tag.GetHashCode();
        }

        public static long GetIdentifier(Measure measure, string Tag)
        {
            int stringHash = Tag.GetHashCode();
            return (measure.IdentifierID * 397) ^ stringHash;
        }
        public static long GetIdentifier(Measure measure, string Tag, int Generation)
        {
            return GetIdentifier(measure, Tag) ^ ((long)Generation * 5183);
        }
        public static long GetIdentifier(Measure measure, int port, int Generation)
        {
            const long prime1 = unchecked((long)0x9E3779B185EBCA87UL);
            const long prime2 = unchecked((long)0xC2B2AE3D27D4EB4FUL);

            long hash = measure.IdentifierID;

            hash ^= (port * prime1) ^ ((long)Generation * prime2);

            hash = (hash << 13) | (hash >> 51); 
            hash *= prime1;

            return hash;
        }

        public static long GetMTGID(this FlowNode node)
        {
            return GetIdentifier(node.ParentMeasure, node.Tag, node.Generation);
        }



        public static long GetInstanceID(this FlowNode node)
        {
            return node.GetHashCode();
        }

        // 상태 저장이 필요한 경우
        public static long GetRandomIdentifier()
        {
            byte[] guidBytes = Guid.NewGuid().ToByteArray();
            long randomLong = BitConverter.ToInt64(guidBytes, 0); 
            return randomLong;
        }

    }
}