using System.Numerics;
using Content.Client.Stylesheets.Palette;
using Content.Client.Stylesheets.SheetletConfigs;
using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client.Stylesheets.Sheetlets;

/// <summary>
/// CARMINE: keeping name for upstream compat but this basically holds button definitions because the only time these r used is for buttons lol
/// </summary>
public static class StyleBoxHelpers
{
    // this is the button style that will be used when none is specified
    // make sure this looks FINE
    public static StyleBoxTexture BaseStyleBox<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var baseBox = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.BaseButtonPath, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile //sets our texture to tile as the button expands, rather than stretching out the texture.
        };
        baseBox.SetPatchMargin(StyleBox.Margin.All, 10); //this defines how many pixels belong to each corner. anything outside of these corners will tile
        baseBox.SetPadding(StyleBox.Margin.All, 1); //this is padding around the outside of the button itself, and not needed ever. keep it at 1
        baseBox.SetContentMarginOverride(StyleBox.Margin.Vertical, 10);
        baseBox.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return baseBox;
    }

    // openleft / square / square / ... / square / openright styles are used in sequential menus because wizden liked them
    // however here they're hard to make look good so i just gave them button 5. it looks Fine, but we might
    // want to migrate them to "switchboard" style buttons later that look better sequentially
    public static StyleBoxTexture OpenLeftStyleBox<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var baseBox = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button5Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        baseBox.SetPatchMargin(StyleBox.Margin.All, 12);
        baseBox.SetPadding(StyleBox.Margin.All, 1);
        baseBox.SetContentMarginOverride(StyleBox.Margin.Vertical, 10);
        baseBox.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return baseBox;
    }

    public static StyleBoxTexture OpenRightStyleBox<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var baseBox = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button5Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        baseBox.SetPatchMargin(StyleBox.Margin.All, 12);
        baseBox.SetPadding(StyleBox.Margin.All, 1);
        baseBox.SetContentMarginOverride(StyleBox.Margin.Vertical, 10);
        baseBox.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return baseBox;
    }

    public static StyleBoxTexture SquareStyleBox<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var baseBox = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button5Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        baseBox.SetPatchMargin(StyleBox.Margin.All, 12); //button 5 has slightly bigger corners
        baseBox.SetPadding(StyleBox.Margin.All, 1);
        baseBox.SetContentMarginOverride(StyleBox.Margin.Vertical, 10);
        baseBox.SetContentMarginOverride(StyleBox.Margin.Horizontal, 10);
        return baseBox;
    }

    //where is this even used?
    public static StyleBoxTexture SmallStyleBox<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var smallBox = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button3Path, NanotrasenStylesheet.TextureRoot),
        };
        var margin = 8;
        smallBox.SetPatchMargin(StyleBox.Margin.All, margin);
        smallBox.SetPadding(StyleBox.Margin.All, 1);
        smallBox.SetContentMarginOverride(StyleBox.Margin.Vertical, margin);
        smallBox.SetContentMarginOverride(StyleBox.Margin.Horizontal, margin);
        return smallBox;
    }

    //CARMINE SPECIFIC BUTTONS
    public static StyleBoxTexture ButtonStyle1<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var buttonStyle = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button1Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        var margin = 10;
        buttonStyle.SetPatchMargin(StyleBox.Margin.All, margin);
        buttonStyle.SetPadding(StyleBox.Margin.All, 1);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Vertical, margin);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Horizontal, margin);
        return buttonStyle;
    }
    public static StyleBoxTexture ButtonStyle2<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var buttonStyle = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button2Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        var margin = 8;
        buttonStyle.SetPatchMargin(StyleBox.Margin.All, margin);
        buttonStyle.SetPadding(StyleBox.Margin.All, 1);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Vertical, margin);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Horizontal, margin);
        return buttonStyle;
    }
    public static StyleBoxTexture ButtonStyle3<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var buttonStyle = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button3Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        var margin = 8;
        buttonStyle.SetPatchMargin(StyleBox.Margin.All, margin);
        buttonStyle.SetPadding(StyleBox.Margin.All, 1);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Vertical, margin);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Horizontal, margin);
        return buttonStyle;
    }
    public static StyleBoxTexture ButtonStyle4<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var buttonStyle = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button4Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        var margin = 16;
        buttonStyle.SetPatchMargin(StyleBox.Margin.All, margin);
        buttonStyle.SetPadding(StyleBox.Margin.All, 1);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Vertical, margin);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Horizontal, margin);
        return buttonStyle;
    }

    public static StyleBoxTexture ButtonStyle5<T>(T sheet) where T : PalettedStylesheet, IButtonConfig
    {
        var buttonStyle = new StyleBoxTexture
        {
            Texture = sheet.GetTextureOr(sheet.Button5Path, NanotrasenStylesheet.TextureRoot),
            Mode = StyleBoxTexture.StretchMode.Tile
        };
        var margin = 12;
        buttonStyle.SetPatchMargin(StyleBox.Margin.All, margin);
        buttonStyle.SetPadding(StyleBox.Margin.All, 1);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Vertical, margin);
        buttonStyle.SetContentMarginOverride(StyleBox.Margin.Horizontal, margin);
        return buttonStyle;
    }
}
