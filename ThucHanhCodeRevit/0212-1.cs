
using System;
using System.IO;
using System.Windows.Forms;

using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ThucHanhCodeRevit
{
    [Transaction(TransactionMode.Manual)]
    internal class _0212_1 : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uidoc =
                commandData.Application.ActiveUIDocument;

            Document doc = uidoc.Document;

            string filePath = @"E:\ShareParameter.txt";

            try
            {
                // 1. Create Shared Parameter file
                if (!File.Exists(filePath))
                {
                    using (File.Create(filePath))
                    {
                    }
                }

                // 2. Set Shared Parameter file
                doc.Application.SharedParametersFilename = filePath;

                DefinitionFile defFile =
                    doc.Application.OpenSharedParameterFile();

                if (defFile == null)
                {
                    message = "Cannot open Shared Parameter File!";
                    return Result.Failed;
                }

                // 3. Create and bind parameter
                using (Transaction trans =
                    new Transaction(doc, "Instance Binding"))
                {
                    trans.Start();

                    bool bindResult =
                        SetNewParameterToTypeWall(
                            commandData.Application,
                            defFile);

                    if (bindResult)
                    {
                        trans.Commit();

                        MessageBox.Show(
                            "Successfully added parameter Note!",
                            "Revit API");
                    }
                    else
                    {
                        trans.RollBack();

                        MessageBox.Show(
                            "Failed to bind parameter Note!",
                            "Revit API");
                    }
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }

        public bool SetNewParameterToTypeWall(
            UIApplication app,
            DefinitionFile myDefinitionFile)
        {
            Document doc = app.ActiveUIDocument.Document;

            // 1. Create or get parameter group
            DefinitionGroups myGroups =
                myDefinitionFile.Groups;

            DefinitionGroup myGroup =
                myGroups.get_Item("Revit API Course")
                ?? myGroups.Create("Revit API Course");

            // 2. Create or get parameter definition
            Definition myDefinition =
                myGroup.Definitions.get_Item("Note");

            if (myDefinition == null)
            {
                ExternalDefinitionCreationOptions option =
                    new ExternalDefinitionCreationOptions(
                        "Note",
                        SpecTypeId.String.Text);

                myDefinition =
                    myGroup.Definitions.Create(option);
            }

            // 3. Create Category Set
            CategorySet myCategories =
                app.Application.Create.NewCategorySet();

            Category myCategory =
                Category.GetCategory(
                    doc,
                    BuiltInCategory.OST_Walls);

            myCategories.Insert(myCategory);

            // 4. Create Instance Binding
            InstanceBinding instanceBinding =
                app.Application.Create.NewInstanceBinding(
                    myCategories);

            // 5. Get Binding Map
            BindingMap bindingMap =
                doc.ParameterBindings;

            // 6. Bind parameter to Walls
            bool bindResult = bindingMap.Insert(
                myDefinition,
                instanceBinding,
                GroupTypeId.Text);

            // If parameter already exists, try updating binding
            if (!bindResult)
            {
                bindResult = bindingMap.ReInsert(
                    myDefinition,
                    instanceBinding,
                    GroupTypeId.Text);
            }

            return bindResult;
        }
    }
}
