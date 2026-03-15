using Content.Client.Stylesheets.SheetletConfigs;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client.Stylesheets.Sheetlets;

[CommonSheetlet]
/// <summary>
/// CARMINE: entire file changed
/// </summary>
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
                .Class(StyleClass.GargoylePanelRight)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.GargoylePanelRight(sheet)),
            E()
                .Class(StyleClass.PanelStyleDark1)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleDark1(sheet)),
            E()
                .Class(StyleClass.PanelStyleDark2)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleDark2(sheet)),
            E()
                .Class(StyleClass.PanelStyleDark3)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleDark3(sheet)),
            E()
                .Class(StyleClass.PanelStyleDark1Clean)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleDark1Clean(sheet)),
            E()
                .Class(StyleClass.PanelStyleGrey1)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleGrey1(sheet)),
            E()
                .Class(StyleClass.PanelStyleGrey2)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleGrey2(sheet)),
            E()
                .Class(StyleClass.PanelStyleScreen1)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleScreen1(sheet)),
            E()
                .Class(StyleClass.PanelStyleScreen2)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleScreen2(sheet)),
            E()
                .Class(StyleClass.PanelStyleScreenClean)
                .Prop(PanelContainer.StylePropertyPanel, PanelHelpers.PanelStyleScreenClean(sheet)),
        ];
    }
}
