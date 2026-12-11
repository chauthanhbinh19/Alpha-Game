using UnityEngine;

namespace SyntheticReverie
{
    /// <summary>Nhận AnimationEvent từ clip (OnImpact) và chuyển lên SyntheticReverieCharacter. Tự được thêm vào GameObject có Animator.</summary>
    [DisallowMultipleComponent]
    public class SyntheticReverieAnimationEventRelay : MonoBehaviour
    {
        public SyntheticReverieCharacter owner;

        public void OnImpact(AnimationEvent e)
        {
            if (owner == null) owner = GetComponentInParent<SyntheticReverieCharacter>();
            string clip = (e != null && e.animatorClipInfo.clip != null) ? e.animatorClipInfo.clip.name : null;
            if (owner != null) owner.HandleImpact(clip);
        }
    }
}
