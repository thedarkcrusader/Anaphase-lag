using Content.Client.Stylesheets.Palette;
using Content.Client.Stylesheets.SheetletConfigs;
using Robust.Shared.Utility;

namespace Content.Client.Stylesheets;

public abstract class CommonStylesheet : PalettedStylesheet, IButtonConfig, IWindowConfig, IIconConfig, ITabContainerConfig,
    ISliderConfig, IRadialMenuConfig, IPlaceholderConfig, ITooltipConfig, IPanelConfig, INanoHeadingConfig,
    ILineEditConfig, IStripebackConfig, ICheckboxConfig, IChatBackgroundConfig
{
    /// <remarks>
    ///     This constructor will not access any virtual or abstract properties, so you can set them from your config.
    /// </remarks>
    protected CommonStylesheet(object config) : base(config) { }

    ResPath ICheckboxConfig.CheckboxUncheckedPath => new("checkbox_unchecked.svg.96dpi.png");
    ResPath ICheckboxConfig.CheckboxCheckedPath => new("checkbox_checked.svg.96dpi.png");

    //ResPath IStripebackConfig.StripebackPath => new("stripeback.svg.96dpi.png"); //moved to carmine

    ResPath INanoHeadingConfig.NanoHeadingPath => new("nanoheading.svg.96dpi.png");

    ResPath ILineEditConfig.LineEditPath => new("lineedit.png");

    ResPath IPanelConfig.GeometricPanelBorderPath => new("geometric_panel_border.svg.96dpi.png");
    ResPath IPanelConfig.BlackPanelDarkThinBorderPath => new("black_panel_dark_thin_border.png");

    ResPath ITooltipConfig.TooltipBoxPath => new("tooltip.png");
    ResPath ITooltipConfig.WhisperBoxPath => new("whisper.png");

    ResPath IPlaceholderConfig.PlaceholderPath => new("placeholder.png");

    ResPath IRadialMenuConfig.ButtonNormalPath => new("Radial/button_normal.png");
    ResPath IRadialMenuConfig.ButtonHoverPath => new("Radial/button_hover.png");
    ResPath IRadialMenuConfig.CloseNormalPath => new("Radial/close_normal.png");
    ResPath IRadialMenuConfig.CloseHoverPath => new("Radial/close_hover.png");
    ResPath IRadialMenuConfig.BackNormalPath => new("Radial/back_normal.png");
    ResPath IRadialMenuConfig.BackHoverPath => new("Radial/back_hover.png");

    // ResPath ISliderConfig.SliderFillPath => new("slider_fill.svg.96dpi.png");

    // ResPath ISliderConfig.SliderOutlinePath => new("slider_outline.svg.96dpi.png");

    // ResPath ISliderConfig.SliderGrabber => new("slider_grabber.svg.96dpi.png");


    ResPath ITabContainerConfig.TabContainerPanelPath => new("tabcontainer_panel.png");

    // ResPath IIconConfig.HelpIconPath => new("help.png");
    // ResPath IIconConfig.CrossIconPath => new("cross.svg.png");
    // ResPath IIconConfig.RefreshIconPath => new("circular_arrow.svg.96dpi.png");
    // ResPath IIconConfig.InvertedTriangleIconPath => new("inverted_triangle.svg.png");

    ResPath IWindowConfig.WindowHeaderTexturePath => new("window_header.png");
    ResPath IWindowConfig.WindowHeaderAlertTexturePath => new("window_header_alert.png");
    ResPath IWindowConfig.WindowBackgroundPath => new("window_background.png");
    ResPath IWindowConfig.WindowBackgroundBorderedPath => new("window_background_bordered.png");
    ResPath IWindowConfig.TransparentWindowBackgroundBorderedPath => new("transparent_window_background_bordered.png");

    //carmine edit: changed buttons to carmine specific ones below
    // ResPath IButtonConfig.BaseButtonPath => new("button.svg.96dpi.png");
    // ResPath IButtonConfig.OpenLeftButtonPath => new("button.svg.96dpi.png");
    // ResPath IButtonConfig.OpenRightButtonPath => new("button.svg.96dpi.png");
    // ResPath IButtonConfig.OpenBothButtonPath => new("button.svg.96dpi.png");
    ResPath IButtonConfig.SmallButtonPath => new("button_small.svg.96dpi.png");
    // ResPath IButtonConfig.RoundedButtonPath => new("rounded_button.svg.96dpi.png");
    // ResPath IButtonConfig.RoundedButtonBorderedPath => new("rounded_button_bordered.svg.96dpi.png");

    ResPath IButtonConfig.MonotoneBaseButtonPath => new("Monotone/monotone_button.svg.96dpi.png");
    ResPath IButtonConfig.MonotoneOpenLeftButtonPath => new("Monotone/monotone_button_open_left.svg.96dpi.png");
    ResPath IButtonConfig.MonotoneOpenRightButtonPath => new("Monotone/monotone_button_open_right.svg.96dpi.png");
    ResPath IButtonConfig.MonotoneOpenBothButtonPath => new("Monotone/monotone_button_open_both.svg.96dpi.png");

    //CARMINE SPECIFIC

    //button palettes
    //you can modify all of the hovered/highlighted/etc elements here by modifying ColorPalette arguments but
    //because we have multiple buttons, just set One mostly clear palette and let the sprite use its color
    ResPath ISliderConfig.SliderFillPath => new("_Carmine/slider_fill.png");
    ResPath ISliderConfig.SliderOutlinePath => new("_Carmine/slider_outline.png");
    ResPath ISliderConfig.SliderGrabber => new("_Carmine/slider.png");

    ColorPalette IButtonConfig.ButtonPalette => Palettes.ButtonStandard;
    ColorPalette IButtonConfig.PositiveButtonPalette => Palettes.ButtonPositive;
    ColorPalette IButtonConfig.NegativeButtonPalette => Palettes.ButtonNegative;

    ResPath IIconConfig.HelpIconPath => new("_Carmine/help.png");
    ResPath IIconConfig.CrossIconPath => new("_Carmine/cross.png");
    ResPath IIconConfig.RefreshIconPath => new("circular_arrow.svg.96dpi.png");
    ResPath IIconConfig.InvertedTriangleIconPath => new("inverted_triangle.svg.png");

    ResPath IChatBackgroundConfig.ChatBackgroundPath => new("_Carmine/chat_background.png");
    ResPath IPanelConfig.BasePanelBorderPath => new("_Carmine/panel_border.png");
    ResPath IPanelConfig.PanelDark1Path => new("_Carmine/panel_dark_1.png");
    ResPath IPanelConfig.PanelDark2Path => new("_Carmine/panel_dark_2.png");
    ResPath IPanelConfig.PanelDark3Path => new("_Carmine/panel_dark_3.png");
    ResPath IPanelConfig.PanelDark1CleanPath => new("_Carmine/panel_dark_1_clean.png");
    ResPath IPanelConfig.PanelGrey1Path => new("_Carmine/panel_grey_1.png");
    ResPath IPanelConfig.PanelGrey2Path => new("_Carmine/panel_grey_2.png");
    ResPath IPanelConfig.PanelScreen1Path => new("_Carmine/panel_screen_1.png");
    ResPath IPanelConfig.PanelScreen2Path => new("_Carmine/panel_screen_2.png");
    ResPath IPanelConfig.PanelScreenCleanPath => new("_Carmine/panel_screen_clean.png");
    ResPath IPanelConfig.OpenLeftPanelBorderPath => new("_Carmine/panel_border_open_left.png");
    ResPath IPanelConfig.OpenRightPanelBorderPath => new("_Carmine/panel_border_open_right.png");
    ResPath IPanelConfig.PanelInnerTexturePath => new("_Carmine/panel_inner_texture.png");
    ResPath IPanelConfig.GargoyleLeftPanelPath => new("_Carmine/gargoyle_left_panel.png");
    ResPath IPanelConfig.GargoyleRightPanelPath => new("_Carmine/gargoyle_right_panel.png");

    ResPath IButtonConfig.RoundedButtonPath => new("_Carmine/button_32x32.png");
    ResPath IButtonConfig.RoundedButtonBorderedPath => new("_Carmine/button_32x32.png");
    ResPath IButtonConfig.Button1Path => new("_Carmine/button_1.png");
    ResPath IButtonConfig.Button2Path => new("_Carmine/button_2.png");
    ResPath IButtonConfig.Button3Path => new("_Carmine/button_3.png");
    ResPath IButtonConfig.Button4Path => new("_Carmine/button_4.png");
    ResPath IButtonConfig.Button5Path => new("_Carmine/button_5.png");
    ResPath IButtonConfig.BaseButtonPath => new("_Carmine/button_1.png");
    ResPath IButtonConfig.OpenLeftButtonPath => new("_Carmine/button_1.png");
    ResPath IButtonConfig.OpenRightButtonPath => new("_Carmine/button_1.png");
    ResPath IButtonConfig.OpenBothButtonPath => new("_Carmine/button_1.png");
    ResPath IStripebackConfig.StripebackPath => new("_Carmine/stripeback.png");
}
