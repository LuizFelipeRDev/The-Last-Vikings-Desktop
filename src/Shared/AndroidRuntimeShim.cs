using System;

// Desktop shim: the original Android assemblies use [Preserve] attributes and
// ResourceIdManager only for the Xamarin.Android linker. They are inert at runtime.
namespace Android.Runtime
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
    public sealed class PreserveAttribute : Attribute
    {
        public PreserveAttribute() { }
        public PreserveAttribute(bool allMembers) { }
        public PreserveAttribute(Type type) { }

        // Used as named argument by Xamarin-generated code: [Preserve(AllMembers = true)]
        public bool AllMembers { get; set; }
    }

    public static class ResourceIdManager
    {
        public static void UpdateIdValues() { }
    }
}
