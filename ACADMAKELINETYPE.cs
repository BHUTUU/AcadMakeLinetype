using System;
using System.Globalization;
using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
namespace ACADMAKELINETYPE
{
    public class ACADMAKELINETYPE
    {
        [CommandMethod("LTMAKE")]
        public void LTFLY()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Database db = doc.Database;
            Editor ed = doc.Editor;
            //<<<-----------Ask Text----------->>>
            PromptStringOptions pso = new PromptStringOptions("\nEnter text : ");
            pso.AllowSpaces = true;
            PromptResult pr = ed.GetString(pso);
            if (pr.Status != PromptStatus.OK) return;
            string txt = pr.StringResult.Trim();
            if (txt == "") return;
            string ltName = txt + "_r";
            //<<<-----------Check Existing----------->>>
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                LinetypeTable ltt = (LinetypeTable)tr.GetObject(db.LinetypeTableId, OpenMode.ForRead);
                if (ltt.Has(ltName))
                {
                    ed.WriteMessage("\nLinetype already exists.");
                    return;
                }
                tr.Commit();
            }
            //<<<-----------Text Width----------->>>
            double textWidth = GetTextWidth(db, txt);
            //<<<-----------Metric / Imperial----------->>>
            bool isMetric = Convert.ToInt32(Application.GetSystemVariable("MEASUREMENT")) == 1;
            //<<<-----------Temp File----------->>>
            string linFile = Path.Combine(Path.GetTempPath(), "generated_linetype.lin");
            if (File.Exists(linFile)) File.Delete(linFile);
            //<<<-----------Write LIN----------->>>
            CultureInfo ci = CultureInfo.InvariantCulture;
            string line1 = "*" + ltName + ", Custom dynamic linetype";
            string line2;
            if (isMetric)
            {
                line2 = "A,12.7,-5.08,[\"" + txt + "\"," + GetCurrentTextStyleName(db) + ",S=2.54,R=1.0,X=-2.54,Y=-1.27],-" + (textWidth * 2.54 - 1.14).ToString("0.00", ci);
            }
            else
            {
                line2 = "A,.5,-.2,[\"" + txt + "\"," + GetCurrentTextStyleName(db) + ",S=.1,R=1.0,X=-0.1,Y=-.05],-" + (textWidth * 0.1 - 0.04).ToString("0.00", ci);
            }
            File.WriteAllLines(linFile, new string[] { line1, line2 });
            //<<<-----------Load Linetype----------->>>
            try
            {
                db.LoadLineTypeFile(ltName, linFile);
                ed.WriteMessage("\nCreated : " + ltName + "\n" + line2);
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage("\nError : " + ex.Message);
            }
            //<<<-----------Delete Temp File----------->>>
            try
            {
                File.Delete(linFile);
            }
            catch { }
        }
        //<<<-----------Get Text Width----------->>>
        private double GetTextWidth(Database db, string txt)
        {
            double width = 1.0;
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                BlockTableRecord ms = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                DBText t = new DBText();
                t.TextString = txt;
                t.Height = 1.0;
                t.Position = Point3d.Origin;
                t.TextStyleId = db.Textstyle;
                ms.AppendEntity(t);
                tr.AddNewlyCreatedDBObject(t, true);
                db.UpdateExt(true);
                Extents3d ext = t.GeometricExtents;
                width = Math.Abs(ext.MaxPoint.X - ext.MinPoint.X);
                t.Erase();
                tr.Commit();
            }
            return width;
        }
        //<<<-----------Get Text Style----------->>>
        private string GetCurrentTextStyleName(Database db)
        {
            string style = "STANDARD";
            using (Transaction tr = db.TransactionManager.StartTransaction())
            {
                TextStyleTableRecord ts = (TextStyleTableRecord)tr.GetObject(db.Textstyle, OpenMode.ForRead);
                style = ts.Name;
                tr.Commit();
            }
            return style;
        }
    }
}