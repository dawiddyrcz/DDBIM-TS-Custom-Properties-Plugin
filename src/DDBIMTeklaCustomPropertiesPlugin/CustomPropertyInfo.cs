using System;

namespace DDBIMTeklaCustomPropertiesPlugin
{
    public class CustomPropertyInfo : IComparable
    {
        public string Name { get; }
        public string Description { get; }

        public CustomPropertyInfo(string name, string description)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Description = description ?? throw new ArgumentNullException(nameof(description));
        }

        public override string ToString()
        {
            return Name;
        }

        public override bool Equals(object obj)
        {
            return Name.Equals(obj);
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }

        public int CompareTo(object obj)
        {
            if (obj is CustomPropertyInfo customPropertyInfo)
                return this.Name.CompareTo(customPropertyInfo.Name);

            return 0;
        }
    }
}
