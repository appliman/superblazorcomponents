using System.Globalization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SuperBlazorComponents.Components.SuperSplitter;

namespace SuperBlazorComponents.Tests;

[TestClass]
public sealed class SuperSplitterTests
{
    [TestMethod]
    [DataRow(SuperSplitterOrientation.Vertical, "width")]
    [DataRow(SuperSplitterOrientation.Horizontal, "height")]
    public async Task UpdateSize_UsesCssDecimalSeparatorInFrenchCulture(
        SuperSplitterOrientation orientation,
        string cssDimension)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");

        try
        {
            await using var context = new BunitContext();
            context.JSInterop.Mode = JSRuntimeMode.Loose;
            RenderFragment panes = builder =>
            {
                builder.OpenComponent<SplitPane>(0);
                builder.CloseComponent();
                builder.OpenComponent<SplitPane>(1);
                builder.CloseComponent();
            };

            var splitter = context.Render<SuperSplitter>(parameters => parameters
                .Add(component => component.Orientation, orientation)
                .Add(component => component.EnableStatePersistence, false)
                .Add(component => component.ChildContent, panes));

            await splitter.InvokeAsync(() => splitter.Instance.UpdateSize(75.25));

            Assert.AreEqual($"{cssDimension}: 75.25%;", splitter.Find(".super-splitter-pane-first").GetAttribute("style"));
            Assert.AreEqual($"{cssDimension}: 24.75%;", splitter.Find(".super-splitter-pane-second").GetAttribute("style"));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
