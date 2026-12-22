using System;
using UnityEngine;

namespace Verity.UI
{
    public sealed class LeverAnimationNotifier : MonoBehaviour
    {
        [SerializeField] private string pullTrigger = "Pull";

        private Animator animator;

        public event Action PullStarted;
        public event Action PullFinished;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void ResetPullAnimation()
        {
            Animator pullAnimator = ResolveAnimator();
            if (pullAnimator != null)
            {
                pullAnimator.Rebind();
            }
        }

        public void BeginPull()
        {
            PullStarted?.Invoke();
            Animator pullAnimator = ResolveAnimator();
            if (pullAnimator != null && !string.IsNullOrEmpty(pullTrigger))
            {
                pullAnimator.SetTrigger(pullTrigger);
            }
        }

        private Animator ResolveAnimator()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            return animator;
        }

        public void NotifyPullFinished()
        {
            PullFinished?.Invoke();
        }
    }
}
