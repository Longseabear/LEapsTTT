using System.Collections.Generic;
using System.Linq;
using TTT.GameObjects;

namespace TTT.Measures
{

    public class UICellMetaSetter : MeasureHelper
    {
        public List<UICellMeta> UICells = new List<UICellMeta>();

        public override void OnSetup()
        {
            UICells = Components.Select(component => component.GetMetaDataComponent<UICellMeta>()).ToList();
        }

        public override void OnPlay()
        {
            foreach (var cell in UICells) cell?.Unbind();
            var targetUICells = Measure.Runtime.Attacker.GetTargetCells(Components.Length, Measure.Runtime.Generation);

            for (int i = 0; i < targetUICells.Count; i++)
            {
                if (i >= UICells.Count) break;
                UICells[i].Bind(targetUICells[i]);
            }
        }

        public override void OnKilled()
        {
            foreach (var item in UICells) item?.Unbind();
        }

        public override void OnNewGeneration()
        {
        }
    }
}
