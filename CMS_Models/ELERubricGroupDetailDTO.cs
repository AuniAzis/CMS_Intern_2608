using System.Collections.Generic;

namespace CMS_Models
{
    // Composite payload for the rubric matrix builder page - a group with its axes
    // (each carrying its own axis values) and every scored cell, in one round trip.
    public class ELERubricGroupDetailDTO
    {
        public ELERubricGroupDTO Group { get; set; }
        public List<ELERubricAxisDetailDTO> Axes { get; set; } = new();
        public List<ELERubricCellDTO> Cells { get; set; } = new();
    }

    public class ELERubricAxisDetailDTO
    {
        public ELERubricAxisDTO Axis { get; set; }
        public List<ELERubricAxisValueDTO> AxisValues { get; set; } = new();
    }
}
