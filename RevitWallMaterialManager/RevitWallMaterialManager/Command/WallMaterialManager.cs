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
    public class WallMaterialManager : IExternalCommand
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
                    TaskDialog td = new TaskDialog("Thông báo");
                    td.MainInstruction = "Preview 3D chỉ khả dụng khi đang ở chế độ View3D.";
                    td.MainContent = "Bạn có muốn tiếp tục mà không có preview 3D không?";
                    td.CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No;
                    td.DefaultButton = TaskDialogResult.Yes;

                    TaskDialogResult result = td.Show();

                    if (result == TaskDialogResult.No)
                    {
                        // User chọn "Không" => hủy lệnh
                        return Result.Cancelled;
                    }

                    // User chọn "Yes" => tiếp tục
                    view3DPreview = null; // hoặc giữ nguyên null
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