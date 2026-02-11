using System.Numerics;
using Content.Client.Stylesheets.Palette;
using Content.Client.Stylesheets.SheetletConfigs;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client.Stylesheets.Sheetlets;

//[CommonSheetlet]
public static class PanelHelpers
{
    // TODO: Figure out a nicer way to store/represent these hardcoded margins. This is icky.
    public static StyleBoxTexture BasePanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var basePanel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelBorderPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        //basePanel.SetPatchMargin(StyleBox.Margin.All, 10); // THIS DECIDES WHAT PART IS THE "BORDER", AKA THE SPACE LEFT INSIDE IS STRETCHED ACROSS THE MIDDLE AND SHOULD BE PURE WHITE
        basePanel.SetPatchMargin(StyleBox.Margin.All, 48); //test high fleet ui
        basePanel.SetPadding(StyleBox.Margin.All, 1);
        basePanel.SetContentMarginOverride(StyleBox.Margin.Vertical, 1); //these decide how far the "inner" content is offset from the border.
        basePanel.SetContentMarginOverride(StyleBox.Margin.Horizontal, 1); //you have to marco-polo this because its not offset like youd expect (equally top/bottom)
        return basePanel;
    }

    public static StyleBoxTexture OpenLeftPanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var openLeftPanel = new StyleBoxTexture(BasePanel(sheet))
        {
            Texture = new AtlasTexture(sheet.GetTextureOr(sheet.OpenLeftPanelBorderPath, NanotrasenStylesheet.TextureRoot),
                UIBox2.FromDimensions(new Vector2(10, 0), new Vector2(14, 24))),
        };
        openLeftPanel.SetPatchMargin(StyleBox.Margin.Left, 0);
        openLeftPanel.SetContentMarginOverride(StyleBox.Margin.Left, 8);
        // openLeftBox.SetPadding(StyleBox.Margin.Left, 1);
        return openLeftPanel;
    }

    public static StyleBoxTexture OpenRightPanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var openRightPanel = new StyleBoxTexture(BasePanel(sheet))
        {
            Texture = new AtlasTexture(sheet.GetTextureOr(sheet.OpenRightPanelBorderPath, NanotrasenStylesheet.TextureRoot),
                UIBox2.FromDimensions(new Vector2(0, 0), new Vector2(14, 24))),
        };
        openRightPanel.SetPatchMargin(StyleBox.Margin.Right, 0);
        openRightPanel.SetContentMarginOverride(StyleBox.Margin.Right, 8);
        openRightPanel.SetPadding(StyleBox.Margin.Right, 1);
        return openRightPanel;
    }
    public static StyleBoxTexture GargoylePanelLeft<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var gargoylePanelLeft = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.GargoyleLeftPanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        gargoylePanelLeft.SetPatchMargin(StyleBox.Margin.All, 1); //test high fleet ui
        gargoylePanelLeft.SetPadding(StyleBox.Margin.All, 1);
        gargoylePanelLeft.SetContentMarginOverride(StyleBox.Margin.Vertical, 1); //these decide how far the "inner" content is offset from the border.
        gargoylePanelLeft.SetContentMarginOverride(StyleBox.Margin.Horizontal, 1); //you have to marco-polo this because its not offset like youd expect (equally top/bottom)
        return gargoylePanelLeft;
    }

    public static StyleBoxTexture GargoylePanelRight<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var gargoylePanelRight = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.GargoyleRightPanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        gargoylePanelRight.SetPatchMargin(StyleBox.Margin.All, 48); //test high fleet ui
        gargoylePanelRight.SetPadding(StyleBox.Margin.All, 1);
        gargoylePanelRight.SetContentMarginOverride(StyleBox.Margin.Vertical, 5); //these decide how far the "inner" content is offset from the border.
        gargoylePanelRight.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10); //you have to marco-polo this because its not offset like youd expect (equally top/bottom)
        return gargoylePanelRight;
    }

    public static StyleBoxTexture ShuttleConsolePanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var shuttleConsolePanel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.ShuttleConsolePanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        shuttleConsolePanel.SetPatchMargin(StyleBox.Margin.All, 32); // 32px corners/edges
        shuttleConsolePanel.SetPadding(StyleBox.Margin.All, 1);
        shuttleConsolePanel.SetContentMarginOverride(StyleBox.Margin.Vertical, 5);
        shuttleConsolePanel.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return shuttleConsolePanel;
    }

    public static StyleBoxTexture GunneryConsolePanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var gunneryConsolePanel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.GunneryConsolePanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        gunneryConsolePanel.SetPatchMargin(StyleBox.Margin.All, 32); // 32px corners/edges
        gunneryConsolePanel.SetPadding(StyleBox.Margin.All, 1);
        gunneryConsolePanel.SetContentMarginOverride(StyleBox.Margin.Vertical, 5);
        gunneryConsolePanel.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return gunneryConsolePanel;
    }

    public static StyleBoxTexture DataPanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var dataPanel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.DataPanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        dataPanel.SetPatchMargin(StyleBox.Margin.All, 30); // 30px corners/edges, temporary CARMINETODO
        dataPanel.SetPadding(StyleBox.Margin.All, 1);
        dataPanel.SetContentMarginOverride(StyleBox.Margin.Vertical, 5);
        dataPanel.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return dataPanel;
    }

    public static StyleBoxTexture EmbossedPanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var embossedPanel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.EmbossedPanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        embossedPanel.SetPatchMargin(StyleBox.Margin.All, 30); // 30px corners/edges, temporary CARMINETODO
        embossedPanel.SetPadding(StyleBox.Margin.All, 1);
        embossedPanel.SetContentMarginOverride(StyleBox.Margin.Vertical, 5);
        embossedPanel.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return embossedPanel;
    }

    public static StyleBoxTexture WindowHeadingBackground<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var windowHeadingBackground = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.WindowHeadingBackgroundPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        windowHeadingBackground.SetPatchMargin(StyleBox.Margin.All, 30);
        windowHeadingBackground.SetPadding(StyleBox.Margin.All, 1);
        windowHeadingBackground.SetContentMarginOverride(StyleBox.Margin.Vertical, 5);
        windowHeadingBackground.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return windowHeadingBackground;
    }
}
