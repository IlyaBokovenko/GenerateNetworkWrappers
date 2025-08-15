using UnityEngine;

namespace Project.Utility.AnimatorUtils
{
    public abstract class AnimatorProperty<T> where T : struct
    {
        protected readonly Animator Animator;
        protected readonly int PropertyId;

        public T Value
        {
            get => GetValue();
            set => SetValue(value);
        }

        protected AnimatorProperty(Animator animator, string propertyName)
        {
            Animator = animator;
            PropertyId = Animator.StringToHash(propertyName);
        }

        public abstract T GetValue();
        public abstract void SetValue(T value);

        public static implicit operator T(AnimatorProperty<T> v) => v.GetValue();
    }
}