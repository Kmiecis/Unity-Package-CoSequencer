using System;

namespace Common.Coroutines
{
    [AttributeUsage(AttributeTargets.Class)]
    internal class NamedReferenceAttribute : Attribute
    {
        public readonly string name;
        public readonly string path;
        public readonly int group;

        public NamedReferenceAttribute(string name = null, string path = null, int group = CoSegmentGroup.Custom)
        {
            this.name = name;
            this.path = path;
            this.group = group;
        }
    }
}
