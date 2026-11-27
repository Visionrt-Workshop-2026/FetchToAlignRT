using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EvilDICOM.Core.Modules;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FetchToAlignRT
{
    public partial class Main : Form
    {
        private bool _updatingTreeChecks;
        public Main()
        {
            InitializeComponent();
            InitializeGUI();
        }
        private void InitializeGUI()
        {
            tvAlignRtPatients.Nodes.Clear();
            DateTime startDate = DateTime.Today;
            DateTime endDate = startDate.AddDays(1);
            var db = AriaInterface.GetPatientsWithAlignTask();
            foreach (DataRow dr in db.Rows)
            {
                string patId = dr.ItemArray[0].ToString();
                //clbAlignRtPatients.Items.Add(patId);
                var plansAndStructureSets = AriaInterface.GetStructureSetAndPlanID(patId);

                AlignPatient patient = new AlignPatient(patId);

                foreach (DataRow row in plansAndStructureSets.Rows)
                {
                    PlanItem planItem = new PlanItem
                    {
                        PlanId = row.ItemArray[0].ToString(),
                        PlanUID = row.ItemArray[3].ToString()
                    };
                    patient.Plans.Add(planItem);
                    StructureSetItem structureSetItem = new StructureSetItem
                    {
                        StructureSetId = row.ItemArray[1].ToString(),
                        StructureSetUID = row.ItemArray[4].ToString()
                    };
                    patient.StructureSets.Add(structureSetItem);
                }
                AddPatientToTree(patient);
            }
        }
        private void AddPatientToTree(AlignPatient patient)
        {
            TreeNode patientNode = new TreeNode(patient.PatID)
            {
                Tag = patient
            };

            TreeNode plansNode = new TreeNode("Plans");

            foreach (PlanItem plan in patient.Plans)
            {
                TreeNode planNode = new TreeNode(plan.PlanId)
                {
                    Tag = plan
                };

                plansNode.Nodes.Add(planNode);
            }

            TreeNode structureSetsNode = new TreeNode("Structure Sets");

            foreach (StructureSetItem structureSet in patient.StructureSets)
            {
                TreeNode structureSetNode =
                    new TreeNode(structureSet.StructureSetId)
                    {
                        Tag = structureSet
                    };

                structureSetsNode.Nodes.Add(structureSetNode);
            }

            patientNode.Nodes.Add(plansNode);
            patientNode.Nodes.Add(structureSetsNode);

            tvAlignRtPatients.Nodes.Add(patientNode);

            patientNode.Expand();
        }
        private void btnExecute_Click(object sender, EventArgs e)
        {
            DcmFunctions dcmFunctions = new DcmFunctions();

            foreach (TreeNode node in GetCheckedNodes(tvAlignRtPatients.Nodes))
            {
                string patID = node.Parent?.Parent?.Text;
                if (patID != null)
                {
                    if (node.Tag is PlanItem plan)
                    {
                        dcmFunctions.QueryAndRetrieveDcms(patID, plan.PlanUID);
                    }
                    else if (node.Tag is StructureSetItem structureSet)
                    {
                        dcmFunctions.QueryAndRetrieveDcms(patID, structureSet.StructureSetUID);
                    }
                }
            }
        }
        private IEnumerable<TreeNode> GetCheckedNodes(TreeNodeCollection nodes)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Checked && node.Tag != null)
                {
                    yield return node;
                }

                foreach (TreeNode child in GetCheckedNodes(node.Nodes))
                {
                    yield return child;
                }
            }
        }
        private void tvAlignRtPatients_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (_updatingTreeChecks)
            {
                return;
            }

            // Only perform the lookup when a plan is checked.
            if (!e.Node.Checked || !(e.Node.Tag is PlanItem plan))
            {
                return;
            }

            TreeNode patientNode = e.Node.Parent?.Parent;

            if (patientNode == null)
            {
                return;
            }

            string patientId = patientNode.Text;

            var db = AriaInterface.GetStructureSetRelatedToPlanID(plan.PlanUID);
            foreach (DataRow dr in db.Rows)
            {
                string structureSetUid = dr.ItemArray[0].ToString();

                if (string.IsNullOrWhiteSpace(structureSetUid))
                {
                    return;
                }

                TreeNode structureSetsCategory = patientNode.Nodes
                    .Cast<TreeNode>()
                    .FirstOrDefault(node => node.Text == "Structure Sets");

                if (structureSetsCategory == null)
                {
                    return;
                }

                TreeNode relatedStructureSetNode = structureSetsCategory.Nodes
                    .Cast<TreeNode>()
                    .FirstOrDefault(node =>
                        node.Tag is StructureSetItem structureSet &&
                        string.Equals(
                            structureSet.StructureSetUID,
                            structureSetUid,
                            StringComparison.OrdinalIgnoreCase));

                if (relatedStructureSetNode == null)
                {
                    return;
                }

                try
                {
                    _updatingTreeChecks = true;
                    relatedStructureSetNode.Checked = true;
                }
                finally
                {
                    _updatingTreeChecks = false;
                }
            }
        }
    }
}
