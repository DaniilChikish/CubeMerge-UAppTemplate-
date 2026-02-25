using UnityEngine;
using System.Collections;

namespace UnityEngine.UI
{
    public interface ILoopScrollDataSource
    {
        void ProvideData(Transform transform, int idx);
    }
}