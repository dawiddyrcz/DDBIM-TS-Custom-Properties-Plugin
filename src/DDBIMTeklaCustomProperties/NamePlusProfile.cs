using System;
using System.ComponentModel.Composition;
using Tekla.Structures.Model;
using Tekla.Structures.CustomPropertyPlugin;

namespace DDBIMTeklaCustomProperties
{
    [Export(typeof(ICustomPropertyPlugin))]
    [ExportMetadata("CustomProperty", "CUSTOM.DD_NAME_PLUS_PROFILE")]
    [ExportMetadata("Description", @"
This property connect part name with part profile. 

Originally created for ifc export. 
")]
    public class NamePlusProfile : ICustomPropertyPlugin
    {
        private readonly Model model = new Model();

        public string GetStringProperty(int objectId)
        {
            var modelObject = model.SelectModelObject(new Tekla.Structures.Identifier(objectId));
            if (modelObject is Part part)
            {
                return part.Name + " " + part.Profile.ProfileString;
            }

            return String.Empty;
        }

        public int GetIntegerProperty(int objectId) => -1;
        public double GetDoubleProperty(int objectId) => -1.0;
    }
}
