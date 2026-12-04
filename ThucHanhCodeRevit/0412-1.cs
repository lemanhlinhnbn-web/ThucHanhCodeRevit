
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThucHanhCodeRevit
{
    [Transaction(TransactionMode.Manual)]
    internal class _0412_1 : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            Selection selElement = uidoc.Selection;

            // Cần chọn đối tượng trước
            StringBuilder strTemp = new StringBuilder();

            foreach (ElementId eleId in selElement.GetElementIds())
            {
                Element elem = doc.GetElement(eleId);

                strTemp.AppendLine("Đây là đối tượng " + elem.Category.Name);

                if (elem.Category.Name == "Walls" ||
                    elem.Category.Name == "Structural Columns" ||
                    elem.Category.Name == "Structural Framing" ||
                    elem.Category.Name == "Doors" ||
                    elem.Category.Name == "Windows")
                {
                    strTemp.AppendLine(getCoordinateString(elem));
                }
            }

            MessageBox.Show(strTemp.ToString());

            return Result.Succeeded;
        }

        // Truy cập vào Location (Vị trí)
        private string getCoordinateString(Element elem)
        {
            string position = "default";

            LocationPoint locationPoint = elem.Location as LocationPoint;

            if (locationPoint != null)
            {
                XYZ point = locationPoint.Point as XYZ;
                position = "Point" + point.ToString();
            }

            LocationCurve locationCurve = elem.Location as LocationCurve;

            if (locationCurve != null)
            {
                Line locationLine = locationCurve.Curve as Line;

                XYZ startPoint = locationLine.GetEndPoint(0);
                XYZ endPoint = locationLine.GetEndPoint(1);

                position = "Start Point: " +
                    startPoint.ToString() +
                    "\nEnd Point: " +
                    endPoint.ToString();
            }

            return position;
        }
    }
}
