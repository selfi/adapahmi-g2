using AdapaHMI.Controls;
using AdapaHMI.Managers;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace AdapaHMI.Pages.Projects
{
    public partial class PanelSelectPage : UserControl
    {
        private ProjectsManager projectsManager;

        public PanelSelectPage(ProjectsManager projectsManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;

            if(NavigationPage.CurrentScreenWidth == 800 && NavigationPage.CurrentScreenHeight == 600)
            {
                projectsListBox.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
                titleLabel2.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
                panelsListBox.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right);
            }
        }

        private void PanelSelectPage_Load(object sender, EventArgs e)
        {
            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;

            projectsListBox.ListBox.SelectedIndexChanged += projectsListBox_SelectedIndexChanged;
            panelsListBox.ListBox.SelectedIndexChanged += panelsListBox_SelectedIndexChanged;

            projectsManager.RefreshProjects();
        }

        private void ProjectsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ProjectsManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "Projects":
                    projectsListBox.ListBox.Enabled = false;
                    projectsListBox.ListBox.BeginUpdate();
                    projectsListBox.ListBox.Items.Clear();
                    if (projectsManager.Projects.Length == 0)
                    {
                        projectsListBox.ListBox.Items.Add("No projects found");
                    }
                    else
                    {
                        projectsListBox.ListBox.Items.AddRange(projectsManager.Projects);
                        projectsListBox.ListBox.Enabled = true;
                    }
                    projectsListBox.ListBox.EndUpdate();

                    int newIndex = Array.IndexOf(projectsManager.Projects, projectsManager.SelectedProject);
                    if (newIndex >= 0)
                    {
                        projectsListBox.ListBox.SelectedIndex = newIndex;
                    }
                    break;
                case "Panels":
                    panelsListBox.ListBox.Enabled = false;
                    panelsListBox.ListBox.BeginUpdate();
                    panelsListBox.ListBox.Items.Clear();
                    if (projectsManager.Panels.Length == 0)
                    {
                        if (projectsManager.SelectedProject != "")
                        {
                            panelsListBox.ListBox.Items.Add("No panels found");
                        }
                    }
                    else
                    {
                        panelsListBox.ListBox.Items.AddRange(projectsManager.Panels);
                        panelsListBox.ListBox.Enabled = true;
                    }
                    panelsListBox.ListBox.EndUpdate();
                    break;
            }
        }

        private void projectsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string exMsg = "";
            try
            {
                if (projectsListBox.ListBox.SelectedItem != null)
                {
                        projectsManager.SelectProject((string)projectsListBox.ListBox.SelectedItem);
                        projectsManager.RefreshProjects();
                }
            }
            catch (IOException ex)
            {
                exMsg = ex.Message;
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "Failed to access projects folder.");
                MainForm.EnableForm();
            }
            catch (Exception ex)
            {
                exMsg = ex.Message;
                // Unknown exception  
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "An unknown error occured.");
                MainForm.EnableForm();
            }
            finally
            {
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when selecting a panel in PanelSelectPage:" + Environment.NewLine + exMsg.ToString());
            }
        }

        private void panelsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string exMsg = "";
            try
            {
                if (panelsListBox.ListBox.SelectedItem != null)
                {
                    projectsManager.SelectPanel((string)panelsListBox.ListBox.SelectedItem);
                    projectsManager.RefreshProjects();
                    projectsManager.RefreshPanels();
                }
            }
            catch (InvalidOperationException ex)
            {
                exMsg = ex.Message;
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "Failed to access panels folder.");
                MainForm.EnableForm();
            }
            catch (FileNotFoundException ex)
            {
                exMsg = ex.Message;
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "Panel file not found.");
                MainForm.EnableForm();
            }
            catch (ArgumentException ex)
            {
                exMsg = ex.Message;
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", string.Format("Panel is not valid. The application threw the error: {0}", ex.Message));
                MainForm.EnableForm();
            }
            catch (FileLoadException ex)
            {
                exMsg = ex.Message;
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "File could not be loaded: " + exMsg);
                MainForm.EnableForm();
            }
            catch (CryptographicException ex)
            {
                exMsg = ex.Message;
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "The XML signature is missing from the selected file.");
                MainForm.EnableForm();
            }
            catch (Exception ex) // Unknown exception
            {
                exMsg = ex.Message;
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "An unknown error occured.");
                MainForm.EnableForm();
            }
            finally
            {
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when selecting a panel in PanelSelectPage:" + Environment.NewLine + exMsg.ToString());
            }
        }

        private void PanelSelectPage_VisibleChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.Visible)
                {
                    try
                    {
                        projectsManager.RefreshProjects();
                    }
                    catch (IOException)
                    {
                        MainForm.DisableForm();
                        TouchMessageBox.Show("Error", "Failed to access projects folder.");
                        MainForm.EnableForm();
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when showing and refreshing PanelSelectPage:" + Environment.NewLine + ex.ToString());
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "An unknown error occured.");
                MainForm.EnableForm();
            }
        }
    }
}
