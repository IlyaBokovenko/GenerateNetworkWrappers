using UnityEngine;

namespace Project.Utility.AnimatorUtils
{
    public class AnimatorVector2
    {
        private readonly AnimatorFloat _x;
        private readonly AnimatorFloat _y;
        
        public AnimatorVector2(Animator animator, string propertyNameX, string propertyNameY)
        {
            _x = new AnimatorFloat(animator, propertyNameX);
            _y = new AnimatorFloat(animator, propertyNameY);
        }
        
        public Vector2 Value
        {
            get => new Vector2(_x, _y);
            set
            {
                _x.Value = value.x;
                _y.Value = value.y;
            }
        }

        public float X
        {
            get => _x.Value;
            set => _x.Value = value;
        }
        
        public float Y
        {
            get => _y.Value;
            set => _y.Value = value;
        }

        public AnimatorFloat PropertyX => _x;
        public AnimatorFloat PropertyY => _y;
    
        public static implicit operator Vector2(AnimatorVector2 v) => v.Value;
    }
}