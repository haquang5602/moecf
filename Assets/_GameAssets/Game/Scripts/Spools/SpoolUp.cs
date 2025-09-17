using UnityEngine;
using System.Collections;

namespace Com.Hapiga.CoffeeMoe.SpoolSlot
{
    public class SpoolUp : MonoBehaviour
    {
        private Animator animator;

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();
        }

        public void PlaySpoolUp()
        {
            if (animator == null)
            { 
                return;
            }

            // Bắt đầu chạy anim ngay
            animator.SetTrigger("Move");
        }


    }
}
