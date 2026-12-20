namespace TTT.Animations
{
    public static class InstanceAnimationFactory
    {
        // Return: play만 하면 되도록 세팅됨
        public static CompositeAnimation GetRingWithCursor(CircleIndicatorAnim.AnimationVariant TargetRingAnim, float DeltaTime = 0f)
        {
            CompositeAnimation anim = CompositeAnimation.Get() as CompositeAnimation;
            
            anim.Append(new CircleIndicatorAnim.Configuration(TargetRingAnim).SetTimerDelta(DeltaTime).Build());
            anim.Append(new AnimCursor.Configuration().SetTimerDelta(DeltaTime).Build());

            return anim;
        }

    }
}