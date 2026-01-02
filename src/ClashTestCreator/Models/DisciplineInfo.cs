using System.Collections.Generic;
using Autodesk.Navisworks.Api;

namespace ClashTestCreator.Models
{
    public class DisciplineInfo
    {
        public string Name { get; set; }
        public SavedItem DisciplineSearchSet { get; set; }
        public GroupItem ClashTestFolder { get; set; }
        public List<SavedItem> SelectionSearchSets { get; set; }
        public bool IsValid { get; set; }
        public List<string> ValidationErrors { get; set; }

        public DisciplineInfo()
        {
            SelectionSearchSets = new List<SavedItem>();
            ValidationErrors = new List<string>();
            IsValid = true;
        }

        public DisciplineInfo(string name) : this()
        {
            Name = name;
        }
    }

    public class ClashTestPair
    {
        public DisciplineInfo LeftDiscipline { get; set; }
        public DisciplineInfo RightDiscipline { get; set; }
        public string TestName => $"{LeftDiscipline.Name} vs {RightDiscipline.Name}";

        public ClashTestPair(DisciplineInfo left, DisciplineInfo right)
        {
            LeftDiscipline = left;
            RightDiscipline = right;
        }
    }
}
