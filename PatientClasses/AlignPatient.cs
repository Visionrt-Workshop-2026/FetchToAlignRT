using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FetchToAlignRT
{
    public class AlignPatient
    {
        private string _patID;
        private List<PlanItem> _plans;
        private List<StructureSetItem> _structureSets;

        public string PatID
        {
            get { return _patID; }
            set { _patID = value; }
        }

        public List<StructureSetItem> StructureSets
        {
            get { return _structureSets; }
            set { _structureSets = value; }
        }

        public List<PlanItem> Plans
        {
            get { return _plans; }
            set { _plans = value; }
        }

        public AlignPatient(string patId)
        {
            _patID = patId;
            _structureSets = new List<StructureSetItem>();
            _plans = new List<PlanItem>();
        }

    }
}
