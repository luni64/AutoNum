using AutoNumber.Infrastructure;
using AutoNumber.ViewModels;
using MahApps.Metro.Controls;
using AutoNumber.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using MahApps.Metro.IconPacks;

namespace AutoNumber.Views;

public partial class TextFormatDialog : MetroWindow
{
    private static readonly ColorConverter DrawingToMediaColorConverter = new();
    private static readonly EnumBooleanConverter PlacementConverter = new();
    private object? _manager;
    private string? _managerTypeName;

    public TextFormatDialog(object manager, string dialogTitle, string fontColorPath, string backgroundColorPath, string fontSizePath)
    {
        InitializeComponent();

        _manager = manager;
        _managerTypeName = manager.GetType().Name;
        DataContext = manager;
        Title = dialogTitle;

        // Show "Use as default" button for all supported formatting managers.
        if (_managerTypeName == nameof(LabelManager) ||
            _managerTypeName == nameof(TitleManager) ||
            _managerTypeName == nameof(ImageInfoManager) ||
            _managerTypeName == nameof(ImageIdManager) ||
            _managerTypeName == nameof(NameManager))
        {
            UseAsDefaultButton.Visibility = Visibility.Visible;
        }

        if (manager is TitleManager or ImageInfoManager)
        {
            TextAlignmentPanel.Visibility = Visibility.Visible;

            BindingOperations.SetBinding(
                TextAlignmentComboBox,
                ComboBox.SelectedValueProperty,
                new Binding(nameof(TextElementManagerBase.Alignment))
                {
                    Mode = BindingMode.TwoWay
                });
        }

        if (manager is NameManager nameManager)
        {
            NameTableOptionsPanel.Visibility = Visibility.Visible;

            BindingOperations.SetBinding(
                NamesBelowRadioButton,
                RadioButton.IsCheckedProperty,
                new Binding(nameof(NameManager.Placement))
                {
                    Mode = BindingMode.TwoWay,
                    Converter = PlacementConverter,
                    ConverterParameter = nameof(NamesPlacement.Below)
                });

            BindingOperations.SetBinding(
                NamesRightRadioButton,
                RadioButton.IsCheckedProperty,
                new Binding(nameof(NameManager.Placement))
                {
                    Mode = BindingMode.TwoWay,
                    Converter = PlacementConverter,
                    ConverterParameter = nameof(NamesPlacement.Right)
                });

            foreach (var element in new FrameworkElement[] { NamesSideWidthLabel, NamesSideWidthSlider, NamesSideWidthText })
            {
                BindingOperations.SetBinding(
                    element,
                    IsEnabledProperty,
                    new Binding(nameof(NameManager.Placement))
                    {
                        Mode = BindingMode.OneWay,
                        Converter = PlacementConverter,
                        ConverterParameter = nameof(NamesPlacement.Right)
                    });
            }

            BindingOperations.SetBinding(
                NamesSideWidthSlider,
                Slider.ValueProperty,
                new Binding(nameof(NameManager.SideWidthScale))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                NamesSideWidthText,
                TextBlock.TextProperty,
                new Binding(nameof(NameManager.SideWidthScale))
                {
                    Mode = BindingMode.OneWay,
                    StringFormat = "{0:P0}"
                });

            BindingOperations.SetBinding(
                NameTableColumnCountComboBox,
                ComboBox.SelectedValueProperty,
                new Binding(nameof(NameManager.NameTableColumnCount))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                ShowRowDividersCheckBox,
                CheckBox.IsCheckedProperty,
                new Binding(nameof(NameManager.ShowRowDividers))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                RowDividerTextTemplateTextBox,
                TextBox.TextProperty,
                new Binding(nameof(NameManager.RowDividerTextTemplate))
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });

            BindingOperations.SetBinding(
                DividerNumbersTextBox,
                TextBox.TextProperty,
                new Binding(nameof(NameManager.DividerNumbersText))
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });

            BindEnumRadio(NamesTableRadioButton, nameof(NameManager.LayoutMode), nameof(NamesLayoutMode.Table));
            BindEnumRadio(NamesFlowRadioButton, nameof(NameManager.LayoutMode), nameof(NamesLayoutMode.Flow));

            // Each layout has options of its own, which stay visible but greyed out for the other
            BindEnabledFor(nameof(NamesLayoutMode.Table), NameTableColumnCountLabel, NameTableColumnCountComboBox);
            BindEnabledFor(nameof(NamesLayoutMode.Flow),
                FlowAlignmentLabel, FlowAlignmentComboBox,
                NumberTextTemplateLabel, NumberTextTemplatePanel,
                FlowRowsAsParagraphsCheckBox);

            BindingOperations.SetBinding(
                FlowAlignmentComboBox,
                ComboBox.SelectedValueProperty,
                new Binding(nameof(NameManager.FlowAlignment))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                NumberTextTemplateTextBox,
                TextBox.TextProperty,
                new Binding(nameof(NameManager.NumberTextTemplate))
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });

            BindingOperations.SetBinding(
                FlowRowsAsParagraphsCheckBox,
                CheckBox.IsCheckedProperty,
                new Binding(nameof(NameManager.FlowRowsAsParagraphs))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                ShowUnnamedNumbersCheckBox,
                CheckBox.IsCheckedProperty,
                new Binding(nameof(NameManager.ShowUnnamedNumbers))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                UnnamedSummaryTextBox,
                TextBox.TextProperty,
                new Binding(nameof(NameManager.UnnamedSummaryText))
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });

            BindingOperations.SetBinding(
                DetailLevelComboBox,
                ComboBox.SelectedValueProperty,
                new Binding(nameof(NameManager.DetailLevel)) { Mode = BindingMode.TwoWay });

            // The summary only exists while the numbers themselves are left out
            BindingOperations.SetBinding(
                UnnamedSummaryTextBox,
                IsEnabledProperty,
                new Binding(nameof(NameManager.ShowUnnamedNumbers))
                {
                    Mode = BindingMode.OneWay,
                    Converter = new InverseBooleanConverter()
                });

            // Only manual numbering divides by number, otherwise the rows decide
            var dividerNumbersVisibility = nameManager.UsesDividerNumbers ? Visibility.Visible : Visibility.Collapsed;
            DividerNumbersLabel.Visibility = dividerNumbersVisibility;
            DividerNumbersPanel.Visibility = dividerNumbersVisibility;
        }

        if (manager is LabelManager labelManager)
        {
            FontManagerControl.ShowEdgeColor = true;
            LabelAnchorPanel.Visibility = Visibility.Visible;

            BindingOperations.SetBinding(
                FaceAnchorPickerControl,
                FaceAnchorPicker.SelectedAnchorProperty,
                new Binding(nameof(LabelManager.FaceLabelAnchor))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                RedetectFacesButton,
                System.Windows.Controls.Primitives.ButtonBase.CommandProperty,
                new Binding(nameof(LabelManager.RedetectFacesCommand)));

            BindingOperations.SetBinding(
                NumberBottomUpCheckBox,
                IsEnabledProperty,
                new Binding(nameof(LabelManager.IsNumberedByRow)) { Mode = BindingMode.OneWay });

            BindingOperations.SetBinding(
                NumberBottomUpCheckBox,
                CheckBox.IsCheckedProperty,
                new Binding(nameof(LabelManager.NumberBottomUp))
                {
                    Mode = BindingMode.TwoWay
                });

            BindingOperations.SetBinding(
                FontManagerControl,
                FontManager.EdgeColorProperty,
                new Binding(nameof(LabelManager.EdgeColor))
                {
                    Mode = BindingMode.TwoWay,
                    Converter = DrawingToMediaColorConverter
                });
        }

        BindFontManager(fontColorPath, backgroundColorPath, fontSizePath);
    }

    private static void BindEnumRadio(RadioButton radioButton, string path, string value)
    {
        BindingOperations.SetBinding(
            radioButton,
            RadioButton.IsCheckedProperty,
            new Binding(path)
            {
                Mode = BindingMode.TwoWay,
                Converter = PlacementConverter,
                ConverterParameter = value
            });
    }

    /// <summary>Enables the elements only while the names list uses the given <see cref="NamesLayoutMode"/>.</summary>
    private static void BindEnabledFor(string layoutMode, params FrameworkElement[] elements)
    {
        foreach (var element in elements)
        {
            BindingOperations.SetBinding(
                element,
                IsEnabledProperty,
                new Binding(nameof(NameManager.LayoutMode))
                {
                    Mode = BindingMode.OneWay,
                    Converter = PlacementConverter,
                    ConverterParameter = layoutMode
                });
        }
    }

    private void BindFontManager(string fontColorPath, string backgroundColorPath, string fontSizePath)
    {
        BindingOperations.SetBinding(
            FontManagerControl,
            FontManager.FontColorProperty,
            new Binding(fontColorPath)
            {
                Mode = BindingMode.TwoWay,
                Converter = DrawingToMediaColorConverter
            });

        BindingOperations.SetBinding(
            FontManagerControl,
            FontManager.BackgroundColorProperty,
            new Binding(backgroundColorPath)
            {
                Mode = BindingMode.TwoWay,
                Converter = DrawingToMediaColorConverter
            });

        // Bind the SelectedScale property to the manager's scale property
        // The slider binding is already handled in FontManager.xaml with the converter
        var scaleBinding = new Binding(fontSizePath) { Mode = BindingMode.TwoWay };

        BindingOperations.SetBinding(
            FontManagerControl,
            FontManager.SelectedScaleProperty,
            scaleBinding);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void UseAsDefault_Click(object sender, RoutedEventArgs e)
    {
        if (_manager == null || _managerTypeName == null)
        {
            return;
        }

        // Read the current formatting values from the manager
        var (currentScale, fontColor, backgroundColor, edgeColor) = _manager switch
        {
            LabelManager lm => (lm.LabelScale, lm.FontColor, lm.BackgroundColor, (System.Drawing.Color?)lm.EdgeColor),
            TitleManager tm => (tm.FontScale, tm.FontColor, tm.BackgroundColor, (System.Drawing.Color?)null),
            ImageInfoManager iim => (iim.FontScale, iim.FontColor, iim.BackgroundColor, (System.Drawing.Color?)null),
            ImageIdManager idm => (idm.FontScale, idm.FontColor, idm.BackgroundColor, (System.Drawing.Color?)null),
            NameManager nm => (nm.FontScale, nm.FontColor, nm.BackgroundColor, (System.Drawing.Color?)null),
            _ => (1.0, System.Drawing.Color.Black, System.Drawing.Color.White, (System.Drawing.Color?)null)
        };

        // Find the SettingsManager in the application's main view model
        // This is a bit of a hack, but we need access to SettingsManager
        if (Owner is MainWindow mainWindow && mainWindow.DataContext is MainVM mainVM)
        {
            mainVM.SettingsManager.UpdateDefaultFormatting(_managerTypeName, currentScale, fontColor, backgroundColor, edgeColor);

            if (_manager is TitleManager titleManager)
            {
                mainVM.SettingsManager.Title.Alignment = titleManager.Alignment;
            }

            if (_manager is ImageInfoManager imageInfoManager)
            {
                mainVM.SettingsManager.ImageInfo.Alignment = imageInfoManager.Alignment;
            }

            if (_manager is LabelManager labelManager)
            {
                mainVM.SettingsManager.FaceLabelAnchor = labelManager.FaceLabelAnchor;
                mainVM.SettingsManager.NumberBottomUp = labelManager.NumberBottomUp;
            }

            if (_manager is NameManager nameManager)
            {
                mainVM.SettingsManager.NamesPlacement = nameManager.Placement;
                mainVM.SettingsManager.NamesSideWidthScale = nameManager.SideWidthScale;
                mainVM.SettingsManager.NamesColumnCount = nameManager.NameTableColumnCount;
                mainVM.SettingsManager.NamesRowDividersEnabled = nameManager.ShowRowDividers;
                mainVM.SettingsManager.NamesRowDividerTemplate = nameManager.RowDividerTextTemplate;
                mainVM.SettingsManager.NamesLayout = nameManager.LayoutMode;
                mainVM.SettingsManager.NamesFlowAlignment = nameManager.FlowAlignment;
                mainVM.SettingsManager.NamesNumberTemplate = nameManager.NumberTextTemplate;
                mainVM.SettingsManager.NamesFlowRowParagraphs = nameManager.FlowRowsAsParagraphs;
                mainVM.SettingsManager.NamesShowUnnamed = nameManager.ShowUnnamedNumbers;
                mainVM.SettingsManager.NamesUnnamedSummaryText = nameManager.UnnamedSummaryText;
                mainVM.SettingsManager.NamesDetailLevel = nameManager.DetailLevel;
            }

            // Setters no longer persist automatically — this button is one of the explicit
            // "the user wants this on disk" moments (the other is the settings dialog's OK).
            mainVM.SettingsManager.Save();

            MessageBox.Show("Die Einstellung wurde als Standardwert übernommen.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
