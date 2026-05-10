using System.ComponentModel.Composition;
using DevToys.Api;
using static DevToys.Api.GUI;

namespace DevToysTreeViewExtension;

[Export(typeof(IGuiTool))]
[Name("Tree View Generator")]
[ToolDisplayInformation(
    IconFontName = "FluentSystemIcons",
    IconGlyph = '',
    GroupName = PredefinedCommonToolGroupNames.Converters,
    ResourceManagerAssemblyIdentifier = nameof(MyResourceAssemblyIdentifier),
    ResourceManagerBaseName = "DevToysTreeViewExtension.Strings",
    ShortDisplayTitleResourceName = nameof(Strings.ShortDisplayTitle),
    LongDisplayTitleResourceName = nameof(Strings.LongDisplayTitle),
    DescriptionResourceName = nameof(Strings.Description),
    AccessibleNameResourceName = nameof(Strings.AccessibleName),
    SearchKeywordsResourceName = nameof(Strings.SearchKeywords))]
internal sealed class TreeViewGuiTool : IGuiTool
{
    private readonly IUIMultiLineTextInput _input = MultiLineTextInput("tree-view-input");
    private readonly IUIMultiLineTextInput _output = MultiLineTextInput("tree-view-output");

    public UIToolView View { get; }

    public TreeViewGuiTool()
    {
        _input
            .Title(Strings.InputLabel)
            .Extendable()
            .AlwaysWrap()
            .OnTextChanged(OnInputChanged);

        _output
            .Title(Strings.OutputLabel)
            .ReadOnly()
            .Extendable()
            .NeverWrap();

        View = new UIToolView(
            isScrollable: false,
            rootElement:
                SplitGrid()
                    .Horizontal()
                    .WithLeftPaneChild(_input)
                    .WithRightPaneChild(_output));
    }

    public void OnDataReceived(string dataTypeName, object? parsedData)
    {
        if (dataTypeName == PredefinedCommonDataTypeNames.Text && parsedData is string text)
        {
            _input.Text(text);
        }
    }

    private void OnInputChanged(string newText)
    {
        _output.Text(TreeViewConverter.Convert(newText));
    }
}
