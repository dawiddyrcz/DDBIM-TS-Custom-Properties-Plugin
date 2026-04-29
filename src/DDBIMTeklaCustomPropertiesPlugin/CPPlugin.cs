using System;
using System.Collections.Generic;
using Tekla.Structures.Plugins;

namespace DDBIMTeklaCustomPropertiesPlugin
{
    public class CPPlugin_StructuresData
    {
        [StructuresField("someAttribute")]
        public string someAttribute;
    }

    [Plugin("DDBIM Custom Properties")]
    [PluginUserInterface(nameof(DDBIMTeklaCustomPropertiesPlugin) + "." + nameof(MainForm))]
    [InputObjectDependency(PluginBase.InputObjectDependency.NOT_DEPENDENT)]

    public class CPPlugin : PluginBase
    {
        private readonly CPPlugin_StructuresData _data;

        public CPPlugin(CPPlugin_StructuresData data)
        {
            _data = data;
        }

        public override List<InputDefinition> DefineInput()
        {
            throw new NotImplementedException();
        }

        public override bool Run(List<InputDefinition> Input)
        {
            throw new NotImplementedException();
        }

    }
}