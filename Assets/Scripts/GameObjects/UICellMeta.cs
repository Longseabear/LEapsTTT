using System;
using TTT.Map;

namespace TTT.GameObjects
{
    public class UICellMeta : MetadataComponent
    {
        public UICell TargetCell { get; private set; }

        public void Bind(UICell cell)
        {
            TargetCell = cell;
            OnDataReady();
        }

        public void Unbind()
        {
            TargetCell = null;
        }
    }
}
