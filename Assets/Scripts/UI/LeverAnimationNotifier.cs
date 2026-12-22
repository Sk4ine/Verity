using System;
using UnityEngine;

namespace Verity.UI
{
    public sealed class LeverAnimationNotifier : MonoBehaviour
    {
        private Animator animator;

        public event Action PullStarted;
        public event Action PullFinished;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void ResetPullAnimation()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (animator != null)
            {
                animator.Rebind();
            }
        }

        public void BeginPull()
        {
            PullStarted?.Invoke();
        }

        public void NotifyPullFinished()
        {
            PullFinished?.Invoke();
        }
    }
}
