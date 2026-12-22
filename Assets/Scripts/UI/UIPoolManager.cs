using System.Collections.Generic;
using UnityEngine;

namespace Verity.UI
{
    public sealed class UIPoolManager : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private RectTransform poolRoot;
        [SerializeField] private int poolSize = 16;

        private readonly Stack<IPooledView> freeViews = new Stack<IPooledView>();
        private readonly HashSet<IPooledView> activeViews = new HashSet<IPooledView>();
        private bool prewarmed;

        private void Awake()
        {
            Prewarm();
        }

        public bool TryAcquire<T>(out T view) where T : class, IPooledView
        {
            Prewarm();
            view = null;
            if (freeViews.Count == 0)
            {
                return false;
            }

            IPooledView candidate = freeViews.Pop();
            if (candidate is T typed)
            {
                activeViews.Add(candidate);
                view = typed;
                return true;
            }

            freeViews.Push(candidate);
            return false;
        }

        public void Release(IPooledView view)
        {
            if (view == null || !activeViews.Remove(view))
            {
                return;
            }

            view.Hide();
            freeViews.Push(view);
        }

        public void HideAll()
        {
            if (activeViews.Count == 0)
            {
                return;
            }

            var activeList = new List<IPooledView>(activeViews);
            activeViews.Clear();
            for (int i = 0; i < activeList.Count; i++)
            {
                IPooledView view = activeList[i];
                if (view != null)
                {
                    view.Hide();
                    freeViews.Push(view);
                }
            }
        }

        private void Prewarm()
        {
            if (prewarmed)
            {
                return;
            }

            prewarmed = true;
            if (prefab == null)
            {
                Debug.LogError("Verity: UIPoolManager prefab is not assigned in the Inspector.", this);
                return;
            }

            Transform parent = poolRoot != null ? poolRoot : transform;
            int count = Mathf.Max(0, poolSize);
            for (int i = 0; i < count; i++)
            {
                GameObject instanceObject = Instantiate(prefab, parent);
                IPooledView view = instanceObject.GetComponentInChildren<IPooledView>(true);
                if (view == null)
                {
                    Debug.LogError("Verity: UIPoolManager prefab has no IPooledView component.", this);
                    Destroy(instanceObject);
                    continue;
                }

                view.Released += HandleViewReleased;
                view.Hide();
                freeViews.Push(view);
            }
        }

        private void HandleViewReleased(IPooledView view)
        {
            if (activeViews.Remove(view))
            {
                freeViews.Push(view);
            }
        }
    }
}
