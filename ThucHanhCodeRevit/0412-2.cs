
using System;
using System.Collections.Generic;
using System.Linq;

using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace ThucHanhCodeRevit
{
    [Transaction(TransactionMode.Manual)]
    public class _0412_2 : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uidoc =
                commandData.Application.ActiveUIDocument;

            Document doc = uidoc.Document;

            try
            {
                XYZ point1 = uidoc.Selection.PickPoint();
                XYZ point2 = uidoc.Selection.PickPoint();
                XYZ point3 = uidoc.Selection.PickPoint();
                XYZ point4 = uidoc.Selection.PickPoint();

                Line line1 = Line.CreateBound(point1, point2);
                Line line2 = Line.CreateBound(point2, point3);
                Line line3 = Line.CreateBound(point3, point4);
                Line line4 = Line.CreateBound(point4, point1);

                CurveLoop curveLoop = new CurveLoop();

                curveLoop.Append(line1);
                curveLoop.Append(line2);
                curveLoop.Append(line3);
                curveLoop.Append(line4);

                List<CurveLoop> profiles =
                    new List<CurveLoop> { curveLoop };

                Level level = new FilteredElementCollector(doc)
                    .OfClass(typeof(Level))
                    .Cast<Level>()
                    .FirstOrDefault(e => e.Name == "1F");

                FloorType floorType =
                    new FilteredElementCollector(doc)
                    .OfClass(typeof(FloorType))
                    .Cast<FloorType>()
                    .FirstOrDefault(e => !e.IsFoundationSlab);

                if (level == null || floorType == null)
                {
                    message = "Cannot find Level or FloorType.";
                    return Result.Failed;
                }

                using (Transaction tx =
                    new Transaction(doc, "Create Sloped Slab"))
                {
                    tx.Start();

                    Floor floor = Floor.Create(
                        doc,
                        profiles,
                        floorType.Id,
                        level.Id,
                        true,
                        line2,
                        0.05
                    );

                    tx.Commit();
                }

                return Result.Succeeded;
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
