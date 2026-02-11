using Robust.Shared.Utility;

namespace Content.Client.Stylesheets.SheetletConfigs;

public interface IPanelConfig : ISheetletConfig
{
    public ResPath GeometricPanelBorderPath { get; }
    public ResPath BlackPanelDarkThinBorderPath { get; }
    public ResPath PanelBorderPath { get; }
    public ResPath OpenLeftPanelBorderPath { get; }
    public ResPath OpenRightPanelBorderPath { get; }
    public ResPath PanelInnerTexturePath { get; }
    public ResPath GargoyleLeftPanelPath { get; } //CARMINE
    public ResPath GargoyleRightPanelPath { get; } //CARMINE
    public ResPath ShuttleConsolePanelPath { get; } //CARMINE
    public ResPath GunneryConsolePanelPath { get; } //CARMINE
    public ResPath DataPanelPath { get; } //CARMINE
    public ResPath EmbossedPanelPath { get; } //CARMINE
    public ResPath WindowHeadingBackgroundPath { get; } //CARMINE
}
