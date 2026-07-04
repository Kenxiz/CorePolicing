using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CorePolicing.Installer
{
    internal sealed class InstallerForm : Form
    {
        private readonly InstallManifest _manifest;
        private readonly InstallValidator _validator;
        private readonly InstallerSettings _settings;

        private TabControl _tabs;
        private TabPage _installTab;
        private TabPage _configTab;
        private TextBox _directoryTextBox;
        private TextBox _statusTextBox;
        private Button _autoInstallButton;
        private Button _browseButton;
        private Button _validateButton;
        private ComboBox _dispatchProviderComboBox;
        private ComboBox _voiceProviderComboBox;
        private ComboBox _aiProviderComboBox;
        private ComboBox _themeComboBox;
        private ComboBox _logLevelComboBox;
        private NumericUpDown _uiScaleUpDown;
        private CheckBox _compatibilityScanningCheckBox;
        private CheckBox _automaticBackupsCheckBox;
        private CheckBox _developerModeCheckBox;

        public InstallerForm()
        {
            _manifest = InstallManifest.Load(AppPaths.ManifestPath);
            _validator = new InstallValidator(_manifest);
            _settings = InstallerSettings.Load();

            Text = "CorePolicing Installer";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(760, 560);
            Size = new Size(820, 610);
            Font = new Font("Segoe UI", 9F);
            BackColor = SystemColors.Control;

            BuildInterface();
            InitializeDirectory();
            RefreshInstallStatus(true);
        }

        private void BuildInterface()
        {
            _tabs = new TabControl();
            _tabs.Dock = DockStyle.Fill;

            _installTab = new TabPage("Installation");
            _configTab = new TabPage("Configuration");

            BuildInstallTab();
            BuildConfigTab();

            _tabs.TabPages.Add(_installTab);
            _tabs.TabPages.Add(_configTab);

            Controls.Add(_tabs);
        }

        private void BuildInstallTab()
        {
            Panel root = new Panel();
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(12);

            GroupBox targetGroup = new GroupBox();
            targetGroup.Text = "GTA V Directory";
            targetGroup.SetBounds(12, 12, 760, 78);
            targetGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            _directoryTextBox = new TextBox();
            _directoryTextBox.SetBounds(16, 32, 610, 24);
            _directoryTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _directoryTextBox.TextChanged += delegate { RefreshInstallStatus(false); };

            _browseButton = new Button();
            _browseButton.Text = "Browse...";
            _browseButton.SetBounds(638, 30, 100, 28);
            _browseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _browseButton.Click += BrowseButtonClick;

            targetGroup.Controls.Add(_directoryTextBox);
            targetGroup.Controls.Add(_browseButton);

            GroupBox statusGroup = new GroupBox();
            statusGroup.Text = "Installation Status";
            statusGroup.SetBounds(12, 102, 760, 320);
            statusGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            _statusTextBox = new TextBox();
            _statusTextBox.Multiline = true;
            _statusTextBox.ReadOnly = true;
            _statusTextBox.ScrollBars = ScrollBars.Vertical;
            _statusTextBox.SetBounds(16, 28, 722, 274);
            _statusTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            _statusTextBox.BackColor = SystemColors.Window;

            statusGroup.Controls.Add(_statusTextBox);

            _autoInstallButton = new Button();
            _autoInstallButton.Text = "Auto Install";
            _autoInstallButton.SetBounds(12, 438, 130, 34);
            _autoInstallButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _autoInstallButton.Click += AutoInstallButtonClick;

            _validateButton = new Button();
            _validateButton.Text = "Validate";
            _validateButton.SetBounds(152, 438, 100, 34);
            _validateButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _validateButton.Click += delegate { RefreshInstallStatus(false); };

            root.Controls.Add(targetGroup);
            root.Controls.Add(statusGroup);
            root.Controls.Add(_autoInstallButton);
            root.Controls.Add(_validateButton);
            _installTab.Controls.Add(root);
        }

        private void BuildConfigTab()
        {
            Panel root = new Panel();
            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(12);

            GroupBox providersGroup = new GroupBox();
            providersGroup.Text = "Providers";
            providersGroup.SetBounds(12, 12, 360, 160);

            _dispatchProviderComboBox = CreateComboBox(160, 28, new[] { "CorePolicing", "NexusDispatch", "Disabled" });
            _voiceProviderComboBox = CreateComboBox(160, 68, new[] { "GrammarPolice", "Disabled" });
            _aiProviderComboBox = CreateComboBox(160, 108, new[] { "NPCI", "Disabled" });

            AddLabel(providersGroup, "Dispatch provider", 16, 31);
            AddLabel(providersGroup, "Voice commands", 16, 71);
            AddLabel(providersGroup, "AI conversation", 16, 111);
            providersGroup.Controls.Add(_dispatchProviderComboBox);
            providersGroup.Controls.Add(_voiceProviderComboBox);
            providersGroup.Controls.Add(_aiProviderComboBox);

            GroupBox interfaceGroup = new GroupBox();
            interfaceGroup.Text = "Interface";
            interfaceGroup.SetBounds(392, 12, 380, 160);
            interfaceGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            _themeComboBox = CreateComboBox(160, 28, new[] { "Classic", "Light", "Dark", "HighContrast" });
            _uiScaleUpDown = new NumericUpDown();
            _uiScaleUpDown.DecimalPlaces = 2;
            _uiScaleUpDown.Increment = 0.05m;
            _uiScaleUpDown.Minimum = 0.75m;
            _uiScaleUpDown.Maximum = 1.50m;
            _uiScaleUpDown.SetBounds(160, 68, 170, 24);

            AddLabel(interfaceGroup, "Theme", 16, 31);
            AddLabel(interfaceGroup, "UI scale", 16, 71);
            interfaceGroup.Controls.Add(_themeComboBox);
            interfaceGroup.Controls.Add(_uiScaleUpDown);

            GroupBox diagnosticsGroup = new GroupBox();
            diagnosticsGroup.Text = "Diagnostics";
            diagnosticsGroup.SetBounds(12, 190, 760, 180);
            diagnosticsGroup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            _logLevelComboBox = CreateComboBox(160, 28, new[] { "Error", "Warning", "Info", "Debug", "Trace" });
            _compatibilityScanningCheckBox = CreateCheckBox("Compatibility scanning", 160, 68);
            _automaticBackupsCheckBox = CreateCheckBox("Automatic backups", 160, 98);
            _developerModeCheckBox = CreateCheckBox("Developer mode", 160, 128);

            AddLabel(diagnosticsGroup, "Log level", 16, 31);
            diagnosticsGroup.Controls.Add(_logLevelComboBox);
            diagnosticsGroup.Controls.Add(_compatibilityScanningCheckBox);
            diagnosticsGroup.Controls.Add(_automaticBackupsCheckBox);
            diagnosticsGroup.Controls.Add(_developerModeCheckBox);

            Button saveButton = new Button();
            saveButton.Text = "Save Configuration";
            saveButton.SetBounds(12, 390, 150, 34);
            saveButton.Click += SaveButtonClick;

            Button reloadButton = new Button();
            reloadButton.Text = "Reload";
            reloadButton.SetBounds(172, 390, 90, 34);
            reloadButton.Click += delegate { LoadConfiguration(); };

            root.Controls.Add(providersGroup);
            root.Controls.Add(interfaceGroup);
            root.Controls.Add(diagnosticsGroup);
            root.Controls.Add(saveButton);
            root.Controls.Add(reloadButton);
            _configTab.Controls.Add(root);
        }

        private void InitializeDirectory()
        {
            string applicationDirectory = AppPaths.ApplicationDirectory;
            if (File.Exists(Path.Combine(applicationDirectory, _manifest.RequiredGameFile)))
            {
                _directoryTextBox.Text = applicationDirectory;
                return;
            }

            if (!string.IsNullOrWhiteSpace(_settings.LastGtaDirectory))
            {
                _directoryTextBox.Text = _settings.LastGtaDirectory;
            }
        }

        private void BrowseButtonClick(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select the GTA V directory containing GTA5.exe.";
                dialog.SelectedPath = Directory.Exists(_directoryTextBox.Text) ? _directoryTextBox.Text : AppPaths.ApplicationDirectory;
                dialog.ShowNewFolderButton = false;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _directoryTextBox.Text = dialog.SelectedPath;
                    SaveLastDirectory();
                    RefreshInstallStatus(false);
                }
            }
        }

        private void AutoInstallButtonClick(object sender, EventArgs e)
        {
            string gtaDirectory = _directoryTextBox.Text.Trim();
            InstallValidationResult preValidation = _validator.Validate(gtaDirectory);

            if (preValidation.Errors.Count > 0)
            {
                _statusTextBox.Text = preValidation.ToStatusText();
                MessageBox.Show(this, "Select a valid GTA V directory before installing.", "CorePolicing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _autoInstallButton.Enabled = false;
                Progress<string> progress = new Progress<string>(delegate(string message)
                {
                    _statusTextBox.AppendText(message + Environment.NewLine);
                });

                _statusTextBox.Clear();
                FileInstaller installer = new FileInstaller(_manifest);
                installer.Install(gtaDirectory, progress);
                installer.CopyInstallerToGameDirectory(gtaDirectory, progress);

                SaveLastDirectory();
                RefreshInstallStatus(false);
                LoadConfiguration();
                _tabs.SelectedTab = _configTab;
                MessageBox.Show(this, "CorePolicing installation is complete.", "CorePolicing", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _statusTextBox.AppendText(Environment.NewLine + ex.Message);
                MessageBox.Show(this, ex.Message, "CorePolicing installation failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _autoInstallButton.Enabled = true;
            }
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            string gtaDirectory = _directoryTextBox.Text.Trim();
            InstallValidationResult validation = _validator.Validate(gtaDirectory);
            if (!validation.IsHealthy)
            {
                MessageBox.Show(this, "CorePolicing must be installed before configuration can be saved.", "CorePolicing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tabs.SelectedTab = _installTab;
                return;
            }

            ConfigurationModel model = new ConfigurationModel();
            model.DispatchProvider = GetComboValue(_dispatchProviderComboBox, "CorePolicing");
            model.VoiceCommandProvider = GetComboValue(_voiceProviderComboBox, "Disabled");
            model.AIConversationProvider = GetComboValue(_aiProviderComboBox, "Disabled");
            model.UiTheme = GetComboValue(_themeComboBox, "Classic");
            model.UiScale = _uiScaleUpDown.Value;
            model.LogLevel = GetComboValue(_logLevelComboBox, "Info");
            model.CompatibilityScanning = _compatibilityScanningCheckBox.Checked;
            model.AutomaticBackups = _automaticBackupsCheckBox.Checked;
            model.DeveloperMode = _developerModeCheckBox.Checked;
            model.Save(gtaDirectory);

            SaveLastDirectory();
            MessageBox.Show(this, "Configuration saved.", "CorePolicing", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshInstallStatus(bool initialLaunch)
        {
            if (_statusTextBox == null || _directoryTextBox == null)
            {
                return;
            }

            InstallValidationResult validation = _validator.Validate(_directoryTextBox.Text.Trim());
            _statusTextBox.Text = validation.ToStatusText();

            if (validation.IsHealthy)
            {
                LoadConfiguration();
                if (initialLaunch)
                {
                    _tabs.SelectedTab = _configTab;
                }
            }
            else if (initialLaunch)
            {
                _tabs.SelectedTab = _installTab;
            }
        }

        private void LoadConfiguration()
        {
            string gtaDirectory = _directoryTextBox.Text.Trim();
            if (!_validator.Validate(gtaDirectory).IsHealthy)
            {
                return;
            }

            ConfigurationModel model = ConfigurationModel.Load(gtaDirectory);
            SelectComboValue(_dispatchProviderComboBox, model.DispatchProvider);
            SelectComboValue(_voiceProviderComboBox, model.VoiceCommandProvider);
            SelectComboValue(_aiProviderComboBox, model.AIConversationProvider);
            SelectComboValue(_themeComboBox, model.UiTheme);
            SelectComboValue(_logLevelComboBox, model.LogLevel);
            _uiScaleUpDown.Value = Clamp(model.UiScale, _uiScaleUpDown.Minimum, _uiScaleUpDown.Maximum);
            _compatibilityScanningCheckBox.Checked = model.CompatibilityScanning;
            _automaticBackupsCheckBox.Checked = model.AutomaticBackups;
            _developerModeCheckBox.Checked = model.DeveloperMode;
        }

        private void SaveLastDirectory()
        {
            _settings.LastGtaDirectory = _directoryTextBox.Text.Trim();
            _settings.Save();
        }

        private static ComboBox CreateComboBox(int x, int y, string[] values)
        {
            ComboBox comboBox = new ComboBox();
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox.SetBounds(x, y, 170, 24);
            comboBox.Items.AddRange(values);
            comboBox.SelectedIndex = 0;
            return comboBox;
        }

        private static CheckBox CreateCheckBox(string text, int x, int y)
        {
            CheckBox checkBox = new CheckBox();
            checkBox.Text = text;
            checkBox.SetBounds(x, y, 220, 24);
            return checkBox;
        }

        private static void AddLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.SetBounds(x, y, 130, 20);
            parent.Controls.Add(label);
        }

        private static void SelectComboValue(ComboBox comboBox, string value)
        {
            int index = comboBox.Items.IndexOf(value);
            comboBox.SelectedIndex = index >= 0 ? index : 0;
        }

        private static string GetComboValue(ComboBox comboBox, string fallback)
        {
            return comboBox.SelectedItem == null ? fallback : comboBox.SelectedItem.ToString();
        }

        private static decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
            {
                return minimum;
            }

            if (value > maximum)
            {
                return maximum;
            }

            return value;
        }
    }
}
