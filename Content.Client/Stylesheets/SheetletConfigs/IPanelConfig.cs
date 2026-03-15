using Robust.Shared.Utility;

namespace Content.Client.Stylesheets.SheetletConfigs;

/// <summary>
/// CARMINE: changed almost all of this file to fit our custom ui
/// </summary>
public interface IPanelConfig : ISheetletConfig
{
    public ResPath GeometricPanelBorderPath { get; }
    public ResPath BlackPanelDarkThinBorderPath { get; }
    public ResPath BasePanelBorderPath { get; }
    public ResPath PanelDark1Path { get; }
    public ResPath PanelDark2Path { get; }
    public ResPath PanelDark3Path { get; }
    public ResPath PanelDark1CleanPath { get; }
    public ResPath PanelGrey1Path { get; }
    public ResPath PanelGrey2Path { get; }
    public ResPath PanelScreen1Path { get; }
    public ResPath PanelScreen2Path { get; }
    public ResPath PanelScreenCleanPath { get; }
    public ResPath OpenLeftPanelBorderPath { get; }
    public ResPath OpenRightPanelBorderPath { get; }
    public ResPath PanelInnerTexturePath { get; }
    public ResPath GargoyleLeftPanelPath { get; }
    public ResPath GargoyleRightPanelPath { get; }
}
