using UnityEngine;

namespace Project.Utility.AnimatorUtils
{
    public class AnimatorFloat : AnimatorProperty<float>
    {
        public AnimatorFloat(Animator animator, string propertyName) : base(animator, propertyName)
        {
        }

        public override float GetValue()
        {
            return Animator.GetFloat(PropertyId);
        }

        public override void SetValue(float value)
        {
            Animator.SetFloat(PropertyId, value);
        }
    }
}