using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Prisoners.Classes
{
    [Serializable]
    [XmlRoot("Prison")]
    public class Prison
    {
        public string Name;
        public string Address;

        [XmlArray("Prisoners")]
        [XmlArrayItem("Prisoner")]
        public List<Prisoner> Prisoners;
    }
}
