using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Dtos
{
    public class ContributionStatics
    {
        public class Rootobject
        {
            public string [] labels { get; set; }
            public Dataset [] datasets { get; set; }
        }

        public class Dataset
        {
            public string label { get; set; }
            public string backgroundColor { get; set; }
            public string borderColor { get; set; }
            public bool pointRadius { get; set; }
            public string pointColor { get; set; }
            public string pointStrokeColor { get; set; }
            public string pointHighlightFill { get; set; }
            public string pointHighlightStroke { get; set; }
            public int[] data { get; set; }
        }
    }
    

}
