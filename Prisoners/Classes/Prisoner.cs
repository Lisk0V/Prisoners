using System;
using System.Collections.Generic;
using System.Text;

namespace Prisoners.Classes
{
    [Serializable]
    public class Prisoner
    {
        public int Id;
        public string FullName;
        public string Crime;
        public int CellNumber;
    }
}
