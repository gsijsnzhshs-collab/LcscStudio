using System;

namespace LcscLoader
{
    internal static class LayerMap
    {
        // AD20 TV6 layer constants: mechanical 1-16 are 57-72, keepout is 56.
        // EasyEDA 新旧数据层名大小写/命名不一致（如 TopSilkLayer 与 topSilkLayer、
        // Multi-Layer 与 all），统一按小写匹配并兼容两套别名。
        public static bool TryMap(string name, out PCB.TV6_Layer layer, out string error)
        {
            error = null;
            var key = string.IsNullOrEmpty(name) ? "" : name.Trim().ToLowerInvariant();
            switch (key)
            {
                case "toplayer": layer = PCB.TV6_Layer.eV6_TopLayer; return true;
                case "bottomlayer": layer = PCB.TV6_Layer.eV6_BottomLayer; return true;
                case "topsilklayer": layer = PCB.TV6_Layer.eV6_TopOverlay; return true;
                case "bottomsilklayer": layer = PCB.TV6_Layer.eV6_BottomOverlay; return true;
                case "toppastemasklayer":
                case "toppasterlayer": layer = PCB.TV6_Layer.eV6_TopPaste; return true;
                case "bottompastemasklayer":
                case "bottompasterlayer": layer = PCB.TV6_Layer.eV6_BottomPaste; return true;
                case "topsoldermasklayer":
                case "topsolderlayer": layer = PCB.TV6_Layer.eV6_TopSolder; return true;
                case "bottomsoldermasklayer":
                case "bottomsolderlayer": layer = PCB.TV6_Layer.eV6_BottomSolder; return true;
                case "boardoutline":
                    layer = PCB.TV6_Layer.eV6_Mechanical1; return true;
                case "multi-layer":
                case "multilayer":
                case "all": layer = PCB.TV6_Layer.eV6_MultiLayer; return true;
                case "topassembly": layer = PCB.TV6_Layer.eV6_Mechanical7; return true;
                case "bottomassembly": layer = PCB.TV6_Layer.eV6_Mechanical8; return true;
                case "mechanical": layer = PCB.TV6_Layer.eV6_Mechanical15; return true;
                case "3dmodel": layer = PCB.TV6_Layer.eV6_Mechanical13; return true;
                case "document": layer = PCB.TV6_Layer.eV6_Mechanical16; return true;
                case "componentshapelayer": layer = PCB.TV6_Layer.eV6_Mechanical9; return true;
                case "leadshapelayer": layer = PCB.TV6_Layer.eV6_Mechanical10; return true;
                case "componentmarkinglayer":
                case "componentpolaritylayer": layer = PCB.TV6_Layer.eV6_Mechanical11; return true;
                default:
                    layer = PCB.TV6_Layer.eV6_NoLayer;
                    error = "未知层 " + name;
                    return false;
            }
        }
    }
}
