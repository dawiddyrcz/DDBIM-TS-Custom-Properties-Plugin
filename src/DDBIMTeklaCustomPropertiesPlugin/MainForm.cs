using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using Tekla.Structures.Dialog;

namespace DDBIMTeklaCustomPropertiesPlugin
{
    public partial class MainForm : PluginFormBase
    {
        private readonly CustomPropertiesFinder customPropertiesFinder = new CustomPropertiesFinder();
        private static int lastSelectedIndex = -1;
        public MainForm()
        {
            InitializeComponent();
            var propertyList = customPropertiesFinder.GetCustomPropertyList();
            listBox1.Items.AddRange(propertyList.ToArray());

            Assembly assembly = Assembly.GetExecutingAssembly();

            //For developer mode assembly location is empty
            if (assembly != null && !string.IsNullOrEmpty(assembly.Location) && System.IO.Path.IsPathRooted(assembly.Location))
            {
                FileVersionInfo fileVersionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
                this.Text = $"{this.Text} {fileVersionInfo.FileMajorPart}.{fileVersionInfo.FileMinorPart} - {ModelSettings.TeklaVersionBeautifullInfo} - www.ddbim.com";
            }
        }

        private static Tekla.Structures.Model.Events events;
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            try
            {
                if (events != null)
                {
                    //If tekla strucutres kill window we have to unregister events from prebious window
                    events.UnRegister();
                    events = null;
                }

                events = new Tekla.Structures.Model.Events();
                events.SelectionChange += Events_SelectionChange;
                events.Register();
            }
            catch { }

            if (lastSelectedIndex < listBox1.Items.Count && lastSelectedIndex >= 0)
            {
                listBox1.SelectedIndex = lastSelectedIndex;
            }
            else if (listBox1.Items.Count > 0)
            {
                listBox1.SelectedIndex = 0;
            }
        }

        private readonly object lockObj = new object();
        private void Events_SelectionChange()
        {
            lock (lockObj)
            {
                try
                {
                    if (listBox1.SelectedItem != null && listBox1.SelectedItem is CustomPropertyInfo customPropertyInfo)
                    {
                        string propertyName = customPropertyInfo.Name;
                        RefreshValueLabel(propertyName);
                    }
                }
                catch { }
            }
        }

        private void RefreshValueLabel(string propertyName)
        {
            var modelSelector = new Tekla.Structures.Model.UI.ModelObjectSelector();
            var selected = modelSelector.GetSelectedObjects();
            if (selected.MoveNext())
            {
                var value = GetPropertyValue(propertyName, selected.Current);
                Invoke(new MethodInvoker(() => valueValue_label.Text = value));
            }
            else
            {
                Invoke(new MethodInvoker(() => valueValue_label.Text = ""));
            }
        }

        private string GetPropertyValue(string propertyName, Tekla.Structures.Model.ModelObject modelObject)
        {
            if (modelObject is null || string.IsNullOrWhiteSpace(propertyName))
                return "";

            string stringValue = "";
            int intValue = 0;
            double doubleValue = 0.0;

            if (modelObject.GetReportProperty(propertyName, ref stringValue) && !string.IsNullOrWhiteSpace(stringValue))
                return stringValue;

            if (modelObject.GetReportProperty(propertyName, ref doubleValue))
                return doubleValue.ToString(CultureInfo.InvariantCulture);

            if (modelObject.GetReportProperty(propertyName, ref intValue))
                return intValue.ToString();

            return "";
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            try
            {
                if (events != null)
                {
                    events.UnRegister();
                    events = null;
                }
            }
            catch { }

            base.OnClosing(e);
        }

        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lastSelectedIndex = listBox1.SelectedIndex;

            if (listBox1.SelectedItem != null && listBox1.SelectedItem is CustomPropertyInfo customPropertyInfo)
            {
                name_textBox.Text = customPropertyInfo.Name;
                description_textBox.Text = customPropertyInfo.Description;
                RefreshValueLabel(customPropertyInfo.Name);
            }
        }

        private void Copy_button_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name_textBox.Text))
                return;

            Clipboard.SetText(name_textBox.Text);
            Tekla.Structures.Model.Operations.Operation.DisplayPrompt("Copied text: " + name_textBox.Text);
        }
    }
}
