using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_NAME")]
    [ExportMetadata("Description", @"
Tekla Structures orgraniser does not return custom plugin conneciton names. 
This property return every plugin name and other object names. Can be used instead of original 'NAME' property. 

Originally created for better object filtering in tekla orgraniser. 
")]
    public class Name : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));

            var reportName = "";
            modelObject.GetReportProperty("NAME", ref reportName);

            if (string.IsNullOrWhiteSpace(reportName))
            {
                if (modelObject is BaseComponent component)
                {
                    reportName = component.Name;
                }
            }

            return reportName;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
