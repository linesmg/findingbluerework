using UnityEngine;

public static class AnimSafeExt
{
    public static void CrossFadeSafe(this Animation anim, string clipName)
    {
        if (anim == null || string.IsNullOrEmpty(clipName)) return;
        if (anim[clipName] != null)
        {
            anim.CrossFade(clipName);
            return;
        }
        // Если клип назван с большой/маленькой буквы (Walk вместо walk)
        foreach (AnimationState s in anim)
        {
            if (s != null && s.name.Equals(clipName, System.StringComparison.OrdinalIgnoreCase))
            {
                anim.CrossFade(s.name);
                return;
            }
        }
    }
}
