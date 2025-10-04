using DG.Tweening;
using UnityEngine;

namespace World.Decorations
{
    sealed class MillBlades: MonoBehaviour
    {
        private void Start()
        {
            transform.DORotate(new Vector3(0, 0, 360f) , 10f, RotateMode.LocalAxisAdd) 
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Incremental);
        }
    }
}
