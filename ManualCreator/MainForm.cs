using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ManualCreator
{
    public partial class MainForm : Form
    {
        private List<DefError> manualEntries;
        private string currentFilePath;
        private string imageSourceDir;
        private string imageOutputDir;

        public MainForm()
        {
            InitializeComponent();
            InitializeUI();
            manualEntries = new List<DefError>();

            TroubleshootingManualExample.CreateAndSaveExample();
        }

        private void InitializeUI()
        {
            this.Text = "Troubleshooting Manual Editor";
            this.Size = new Size(1200, 800);

            // Create main menu
            var menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("New", null, (s, e) => NewManual());
            fileMenu.DropDownItems.Add("Open", null, (s, e) => OpenManual());
            fileMenu.DropDownItems.Add("Save", null, (s, e) => SaveManual());
            fileMenu.DropDownItems.Add("Save As", null, (s, e) => SaveManualAs());
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Export HTML", null, (s, e) => ExportToHtml());
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());
            menuStrip.Items.Add(fileMenu);

            var editMenu = new ToolStripMenuItem("Edit");
            editMenu.DropDownItems.Add("Add Error Entry", null, (s, e) => AddErrorEntry());
            editMenu.DropDownItems.Add("Add Step", null, (s, e) => AddStep());
            editMenu.DropDownItems.Add("Add Image", null, (s, e) => AddImage());
            menuStrip.Items.Add(editMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Create split container
            var splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 300
            };

            // Create error list
            var errorList = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true
            };
            errorList.Columns.Add("Error Code", 100);
            errorList.Columns.Add("Error Name", 200);
            errorList.SelectedIndexChanged += ErrorList_SelectedIndexChanged;

            // Create property grid
            var propertyGrid = new PropertyGrid
            {
                Dock = DockStyle.Fill
            };

            splitContainer.Panel1.Controls.Add(errorList);
            splitContainer.Panel2.Controls.Add(propertyGrid);

            this.Controls.Add(splitContainer);
        }

        private void NewManual()
        {
            if (MessageBox.Show("Create new manual? Unsaved changes will be lost.", "New Manual",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                manualEntries.Clear();
                currentFilePath = null;
                UpdateErrorList();
            }
        }

        private void OpenManual()
        {
            using (var dialog = new OpenFileDialog
            {
                Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*",
                Title = "Open Troubleshooting Manual"
            })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        manualEntries = DefError.LoadFromXml(dialog.FileName);
                        currentFilePath = dialog.FileName;
                        UpdateErrorList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading file: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SaveManual()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveManualAs();
            }
            else
            {
                SaveManualToFile(currentFilePath);
            }
        }

        private void SaveManualAs()
        {
            using (var dialog = new SaveFileDialog
            {
                Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*",
                Title = "Save Troubleshooting Manual"
            })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    SaveManualToFile(dialog.FileName);
                }
            }
        }

        private void SaveManualToFile(string filePath)
        {
            try
            {
                DefError.SaveToXml(manualEntries, filePath);
                currentFilePath = filePath;
                MessageBox.Show("Manual saved successfully.", "Save",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToHtml()
        {
            using (var dialog = new SaveFileDialog
            {
                Filter = "HTML files (*.html)|*.html|All files (*.*)|*.*",
                Title = "Export to HTML"
            })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        TroubleshootingManualExample.GenerateHtmlManual();
                        MessageBox.Show("HTML manual generated successfully.", "Export",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error generating HTML: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AddErrorEntry()
        {
            var error = new DefError
            {
                ErrorCode = manualEntries.Count + 1001,
                ErrorName = $"ERROR_{manualEntries.Count + 1}",
                Description = "Enter error description here",
                Steps = new List<DefError.TroubleshootingStep>(),
                Images = new List<DefError.ManualImage>()
            };

            manualEntries.Add(error);
            UpdateErrorList();
        }

        private void AddStep()
        {
            var selectedError = GetSelectedError();
            if (selectedError != null)
            {
                var step = new DefError.TroubleshootingStep
                {
                    StepNumber = selectedError.Steps.Count + 1,
                    Action = "Enter action here",
                    ExpectedResult = "Enter expected result here",
                    Notes = "Enter notes here",
                    StepImages = new List<DefError.ManualImage>()
                };

                selectedError.Steps.Add(step);
                UpdateErrorList();
            }
        }

        private void AddImage()
        {
            using (var dialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All files (*.*)|*.*",
                Title = "Add Image"
            })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var selectedError = GetSelectedError();
                    if (selectedError != null)
                    {
                        var image = new DefError.ManualImage
                        {
                            FilePath = dialog.FileName,
                            Caption = "Enter image caption here",
                            AltText = "Enter alternative text here",
                            Width = 800,
                            Height = 400
                        };

                        selectedError.Images.Add(image);
                        UpdateErrorList();
                    }
                }
            }
        }

        private void UpdateErrorList()
        {
            var errorList = (ListView)Controls.Find("errorList", true)[0];
            errorList.Items.Clear();

            foreach (var error in manualEntries)
            {
                var item = new ListViewItem(error.ErrorCode.ToString());
                item.SubItems.Add(error.ErrorName);
                item.Tag = error;
                errorList.Items.Add(item);
            }
        }

        private DefError GetSelectedError()
        {
            var errorList = (ListView)Controls.Find("errorList", true)[0];
            if (errorList.SelectedItems.Count > 0)
            {
                return (DefError)errorList.SelectedItems[0].Tag;
            }
            return null;
        }

        private void ErrorList_SelectedIndexChanged(object sender, EventArgs e)
        {
            var propertyGrid = (PropertyGrid)Controls.Find("propertyGrid", true)[0];
            propertyGrid.SelectedObject = GetSelectedError();
        }
    }
} 