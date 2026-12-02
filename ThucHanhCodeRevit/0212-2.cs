
using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.Attributes;

namespace ThucHanhCodeRevit
{
    [Transaction(TransactionMode.Manual)]
    internal class _0212_2 : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            try
            {
                // Lấy thông tin Revit
                UIDocument uidoc =
                    commandData.Application.ActiveUIDocument;

                Document doc = uidoc.Document;

                // Lấy danh sách đối tượng được chọn
                ICollection<ElementId> ids =
                    uidoc.Selection.GetElementIds();

                // Kiểm tra đối tượng được chọn
                if (ids.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn các đối tượng Wall!");
                    return Result.Cancelled;
                }

                // Xác định đường dẫn lưu file
                string modelPath = doc.PathName;

                string saveFolder;

                if (!string.IsNullOrEmpty(modelPath))
                {
                    saveFolder = Path.GetDirectoryName(modelPath);
                }
                else
                {
                    saveFolder = Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments);
                }

                string resultPath = Path.Combine(
                    saveFolder,
                    "Result.txt");

                // Tạo file và ghi dữ liệu
                using (StreamWriter sw = new StreamWriter(
                    resultPath, false, System.Text.Encoding.UTF8))
                {
                    // Ghi tiêu đề
                    sw.WriteLine(
                        "Base Constraint\tVolume\tArea\tLength");

                    foreach (ElementId elemId in ids)
                    {
                        // Lấy đối tượng Element
                        Element elem = doc.GetElement(elemId);

                        // Kiểm tra có phải Wall không
                        Wall wall = elem as Wall;

                        if (wall != null)
                        {
                            // Lấy thông tin của tường
                            string condition =
                                findCondition(wall, doc);

                            double volume =
                                findVolume(wall);

                            double area =
                                findArea(wall);

                            double length =
                                findLength(wall);

                            // Ghi dữ liệu vào file
                            sw.WriteLine(
                                condition + "\t" +
                                volume + "\t" +
                                area + "\t" +
                                length);
                        }
                    }
                }

                // Thông báo lưu file thành công
                MessageBox.Show(
                    "Đã lưu file dữ liệu của tường thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Mở file Result.txt bằng Notepad
                Process.Start(
                    "notepad.exe",
                    "\"" + resultPath + "\"");

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;

                MessageBox.Show(
                    "Có lỗi xảy ra: " + ex.Message,
                    "Lỗi");

                return Result.Failed;
            }
        }

        // Hàm tìm Volume
        private double findVolume(Element elem)
        {
            double volume = 0.0;

            Parameter param =
                elem.LookupParameter("Volume");

            if (param != null &&
                param.StorageType == StorageType.Double)
            {
                volume = param.AsDouble();
            }

            return volume;
        }

        // Hàm tìm Base Constraint
        private string findCondition(
            Element elem,
            Document doc)
        {
            string name = "";

            Parameter param =
                elem.LookupParameter("Base Constraint");

            if (param != null &&
                param.StorageType == StorageType.ElementId)
            {
                Element level =
                    doc.GetElement(param.AsElementId());

                if (level != null)
                {
                    name = level.Name;
                }
            }

            return name;
        }

        // Hàm tìm Area
        private double findArea(Element elem)
        {
            double area = 0.0;

            Parameter param =
                elem.LookupParameter("Area");

            if (param != null &&
                param.StorageType == StorageType.Double)
            {
                area = param.AsDouble();
            }

            return area;
        }

        // Hàm tìm Length
        private double findLength(Element elem)
        {
            double length = 0.0;

            Parameter param =
                elem.LookupParameter("Length");

            if (param != null &&
                param.StorageType == StorageType.Double)
            {
                length = param.AsDouble();
            }

            return length;
        }
    }
}
