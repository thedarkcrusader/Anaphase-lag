using Content.Client.Stylesheets.SheetletConfigs;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client.Stylesheets.Sheetlets;

[CommonSheetlet]
public sealed class PanelSheetlet<T> : Sheetlet<T> where T : PalettedStylesheet, IPanelConfig
{
    public override StyleRule[] GetRules(T sheet, object config)
    {
        IPanelConfig buttonCfg = sheet;

        var boxLight = new StyleBoxFlat()
        {
            BackgroundColor = sheet.SecondaryPalette.BackgroundLight,
            // Texture = sheet.GetTextureOr(stripebackCfg.StripebackPath, NanotrasenStylesheet.TextureRoot), //this does not work
            // Mode = StyleBoxTexture.StretchMode.Tile,
        };
        var boxDark = new StyleBoxFlat()
        {
            BackgroundColor = sheet.SecondaryPalette.BackgroundDark,
        };
        var boxPositive = new StyleBoxFlat { BackgroundColor = sheet.PositivePalette.Background };
        var boxNegative = new StyleBoxFlat { BackgroundColor = sheet.NegativePalette.Background };
        var boxHighlight = new StyleBoxFlat { BackgroundColor = sheet.HighlightPalette.Background };

        return
        [
            E<PanelContainer>().Class(StyleClass.PanelLight).Panel(boxLight),
            E<PanelContainer>().Class(StyleClass.PanelDark).Panel(boxDark),

            E<PanelContainer>().Class(StyleClass.Positive).Panel(boxPositive),
            E<PanelContainer>().Class(StyleClass.Negative).Panel(boxNegative),
            E<PanelContainer>().Class(StyleClass.Highlight).Panel(boxHighlight),

            E<PanelContainer>()
                .Class("BackgroundDark")
                .Prop(PanelContainer.StylePropertyPanel, new StyleBoxFlat(Color.FromHex("#25252A"))),

            // panels that have the same corner bezels as buttons //carmine edit: no the fuck they dont anymore
            E()
                .Class(StyleClass.BackgroundPanel)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.BasePanel(sheet)),
            E()
                .Class(StyleClass.BackgroundPanelOpenLeft)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.OpenLeftPanel(sheet)),
            E()
                .Class(StyleClass.BackgroundPanelOpenRight)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.OpenRightPanel(sheet)),
            E()
                .Class(StyleClass.GargoylePanelLeft)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.GargoylePanelLeft(sheet)),
            E()
                .Class(StyleClass.GargoylePanelRight)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.GargoylePanelRight(sheet)),
            E()
                .Class(StyleClass.ShuttleConsolePanel)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.ShuttleConsolePanel(sheet)),
            E()
                .Class(StyleClass.GunneryConsolePanel)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.GunneryConsolePanel(sheet)),
            E()
                .Class(StyleClass.DataPanel)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.DataPanel(sheet)),
            E()
                .Class(StyleClass.EmbossedPanel)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.EmbossedPanel(sheet)),
            E()
                .Class(StyleClass.WindowHeadingBackground)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.WindowHeadingBackground(sheet)),
        ];
    }
}
