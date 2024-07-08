public static class AOTStubsIL2CPP
{
    [UnityEngine.Scripting.Preserve]
    public static void Stub()
    {
        new BoolIntInvokable(null, string.Empty);
    }
    
    class BoolIntInvokable : InvokableCallback<int, bool>
    {
        public BoolIntInvokable (object target, string methodName) : base(target, methodName) { }
    }
}