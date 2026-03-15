using System.Numerics;
using Content.Client.Stylesheets.SheetletConfigs;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.Graphics;

namespace Content.Client.Stylesheets.Sheetlets;

/// <summary>
/// CARMINE: defines helpers for various panels
/// </summary>
public static class PanelHelpers
{
    //This is the panel that gets used everywhere if none are defined. Make sure it looks mostly fine.
    public static StyleBoxTexture BasePanel<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var basePanel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelDark1Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile //sets our texture to tile as the panel expands, rather than stretching out the texture.
        };
        basePanel.SetPatchMargin(StyleBox.Margin.All, 24);//this defines how many pixels belong to each corner. anything outside of these corners will tile
        basePanel.SetPadding(StyleBox.Margin.All, 1); //this is padding around the outside of the panel itself, and not needed ever. keep it at 1
        //this overrides the margin of the CONTENT on the inside. this is useful for when your tiling starts at 30 but your content looks better if it overlaps it at 8.
        var contentMargin = 8;
        basePanel.SetContentMarginOverride(StyleBox.Margin.Vertical, contentMargin);
        basePanel.SetContentMarginOverride(StyleBox.Margin.Horizontal, contentMargin);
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
        openLeftPanel.SetPadding(StyleBox.Margin.Left, 1);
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
    //CARMINE SPECIFIC

    //GARGOYLE UI
    public static StyleBoxTexture GargoylePanelLeft<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var gargoylePanelLeft = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.GargoyleLeftPanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        gargoylePanelLeft.SetPatchMargin(StyleBox.Margin.All, 1);
        gargoylePanelLeft.SetPadding(StyleBox.Margin.All, 1);
        gargoylePanelLeft.SetContentMarginOverride(StyleBox.Margin.Vertical, 1);
        gargoylePanelLeft.SetContentMarginOverride(StyleBox.Margin.Horizontal, 1);
        return gargoylePanelLeft;
    }

    //GARGOYLE UI
    public static StyleBoxTexture GargoylePanelRight<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var gargoylePanelRight = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.GargoyleRightPanelPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        gargoylePanelRight.SetPatchMargin(StyleBox.Margin.All, 48);
        gargoylePanelRight.SetPadding(StyleBox.Margin.All, 1);
        gargoylePanelRight.SetContentMarginOverride(StyleBox.Margin.Vertical, 5);
        gargoylePanelRight.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return gargoylePanelRight;
    }

    public static StyleBoxTexture PanelStyleDark1<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelDark1Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.All, 24);
        panel.SetPadding(StyleBox.Margin.All, 1);
        var contentMargin = 8;
        panel.SetContentMarginOverride(StyleBox.Margin.Vertical, contentMargin);
        panel.SetContentMarginOverride(StyleBox.Margin.Horizontal, contentMargin);
        return panel;
    }

    public static StyleBoxTexture PanelStyleDark2<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelDark2Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.All, 28);
        panel.SetPadding(StyleBox.Margin.All, 1);
        var contentMargin = 24;
        panel.SetContentMarginOverride(StyleBox.Margin.Vertical, contentMargin);
        panel.SetContentMarginOverride(StyleBox.Margin.Horizontal, contentMargin);
        return panel;
    }

    public static StyleBoxTexture PanelStyleDark3<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelDark3Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.Top, 16);
        panel.SetPatchMargin(StyleBox.Margin.Right, 16);
        panel.SetPatchMargin(StyleBox.Margin.Bottom, 10);
        panel.SetPatchMargin(StyleBox.Margin.Left, 16);

        panel.SetPadding(StyleBox.Margin.All, 1);

        panel.SetContentMarginOverride(StyleBox.Margin.Top, 18);
        panel.SetContentMarginOverride(StyleBox.Margin.Right, 18);
        panel.SetContentMarginOverride(StyleBox.Margin.Bottom, 12);
        panel.SetContentMarginOverride(StyleBox.Margin.Left, 18);
        return panel;
    }

    public static StyleBoxTexture PanelStyleDark1Clean<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelDark1CleanPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.All, 20);
        panel.SetPadding(StyleBox.Margin.All, 1);
        var contentMargin = 8;
        panel.SetContentMarginOverride(StyleBox.Margin.Vertical, contentMargin);
        panel.SetContentMarginOverride(StyleBox.Margin.Horizontal, contentMargin);
        return panel;
    }
    public static StyleBoxTexture PanelStyleGrey1<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelGrey1Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.Top, 14);
        panel.SetPatchMargin(StyleBox.Margin.Right, 18);
        panel.SetPatchMargin(StyleBox.Margin.Bottom, 28);
        panel.SetPatchMargin(StyleBox.Margin.Left, 18);

        panel.SetPadding(StyleBox.Margin.All, 1);

        panel.SetContentMarginOverride(StyleBox.Margin.Top, 14);
        panel.SetContentMarginOverride(StyleBox.Margin.Right, 12);
        panel.SetContentMarginOverride(StyleBox.Margin.Bottom, 28);
        panel.SetContentMarginOverride(StyleBox.Margin.Left, 12);
        return panel;
    }

    public static StyleBoxTexture PanelStyleGrey2<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelGrey2Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.All, 8);
        panel.SetPadding(StyleBox.Margin.All, 1);
        var contentMargin = 8;
        panel.SetContentMarginOverride(StyleBox.Margin.Vertical, contentMargin);
        panel.SetContentMarginOverride(StyleBox.Margin.Horizontal, contentMargin);
        return panel;
    }

    public static StyleBoxTexture PanelStyleScreen1<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelScreen1Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.Top, 36);
        panel.SetPatchMargin(StyleBox.Margin.Right, 24);
        panel.SetPatchMargin(StyleBox.Margin.Bottom, 20);
        panel.SetPatchMargin(StyleBox.Margin.Left, 24);

        panel.SetPadding(StyleBox.Margin.All, 1);

        panel.SetContentMarginOverride(StyleBox.Margin.Top, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Right, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Bottom, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Left, 20);
        return panel;
    }

    public static StyleBoxTexture PanelStyleScreen2<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelScreen2Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.Top, 36);
        panel.SetPatchMargin(StyleBox.Margin.Right, 24);
        panel.SetPatchMargin(StyleBox.Margin.Bottom, 20);
        panel.SetPatchMargin(StyleBox.Margin.Left, 32);

        panel.SetPadding(StyleBox.Margin.All, 1);

        panel.SetContentMarginOverride(StyleBox.Margin.Top, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Right, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Bottom, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Left, 20);
        return panel;
    }
    public static StyleBoxTexture PanelStyleScreenClean<T>(T sheet) where T : PalettedStylesheet, IPanelConfig
    {
        var panel = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.PanelScreenCleanPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        panel.SetPatchMargin(StyleBox.Margin.Top, 36);
        panel.SetPatchMargin(StyleBox.Margin.Right, 24);
        panel.SetPatchMargin(StyleBox.Margin.Bottom, 20);
        panel.SetPatchMargin(StyleBox.Margin.Left, 32);

        panel.SetPadding(StyleBox.Margin.All, 1);

        panel.SetContentMarginOverride(StyleBox.Margin.Top, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Right, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Bottom, 20);
        panel.SetContentMarginOverride(StyleBox.Margin.Left, 20);
        return panel;
    }

}
