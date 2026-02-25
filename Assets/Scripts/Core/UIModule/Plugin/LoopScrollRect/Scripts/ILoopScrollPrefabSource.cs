using UnityEngine;
using System.Collections;

namespace UnityEngine.UI
{
    public interface ILoopScrollPrefabSource
    {
        GameObject GetFreeObject(int index);

        void ReturnObject(Transform trans);
    }
}
