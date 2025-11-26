#region Name spaces

using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitWallMaterialManager.UI;
using RevitWallMaterialManager.Utils;
using System.Collections.Generic;
using RevitWallMaterialManager.WallSetter;
using System.Windows.Forms;
using System;
using static RevitWallMaterialManager.UI.FormSetCompoundStructureCore;
using View = Autodesk.Revit.DB.View;

#endregion Name spaces

namespace RevitWallMaterialManager.Command
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                if (commandData == null)
                {
                    message = "CommandData is null.";
                    return Result.Failed;
                }

                UIDocument uiDoc = commandData.Application.ActiveUIDocument;
                Document doc = uiDoc.Document;

                View activeView = doc.ActiveView;
                View3D view3DPreview = activeView as View3D;
                // Nếu không phải 3D view, thông báo cho user
                if (view3DPreview == null)
                {
                    TaskDialog.Show("Thông báo",
                        "Preview 3D chỉ khả dụng khi đang ở chế độ View3D.\n" +
                        "Vui lòng chuyển sang một View3D để xem preview.");
                }

                List<Wall> walls = Common.GetAllWalls(doc);
                List<Material> materials = Common.GetAllMaterials(doc);
                List<Level> levels = Common.GetAllLevels(doc);
                List<SetCompoundStructureCore> customData = Common.BuildCustomWallData(walls);
                List<WallType> wallTypeList = Common.FilterWallType(doc);

                using (FormSetCompoundStructureCore form =
                    new FormSetCompoundStructureCore(customData, levels, materials, wallTypeList, doc, view3DPreview))
                {
                    DialogResult result = form.ShowDialog();
                    if (result != DialogResult.OK)
                        return Result.Cancelled;
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}