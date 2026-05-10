# DevToys Tree View Extension

[English](README.md) | [한국어](README.ko.md)

A [DevToys](https://devtoys.app) 2.x extension that converts indented text into a box-drawing tree diagram — like the popular [tree.nathanfriend.com](https://tree.nathanfriend.com), but inside DevToys.

## Example

**Input** (use `Tab` to indent):

```
Edit me to generate
	a
		nice
			tree
				diagram!
				:)
	Use indentation
		to indicate
			file
			and
			folder
			nesting.
		- You can even
			- use
				- markdown
				- bullets!
```

**Output:**

```
Edit me to generate/
├── a/
│   └── nice/
│       └── tree/
│           ├── diagram!
│           └── :)
└── Use indentation/
    ├── to indicate/
    │   ├── file
    │   ├── and
    │   ├── folder
    │   └── nesting.
    └── You can even/
        └── use/
            ├── markdown
            └── bullets!
```

## Features

- **Auto indent detection** — works with tabs, spaces, or mixed; depth is inferred from leading whitespace via a stack-based parser, so any consistent style works.
- **Bullet stripping** — leading `-`, `*`, `+`, `•` markers are removed so Markdown-style outlines convert cleanly.
- **Folder annotation** — nodes that have children are automatically suffixed with `/`.
- **Multi-root support** — paste multiple top-level entries; each becomes its own tree.
- **Live preview** — output updates as you type.

## Installation

### From a `.nupkg` file

1. Download the latest `DevToysTreeViewExtension.<version>.nupkg`.
2. Open DevToys → **Settings → Manage Extensions → Install**.
3. Select the `.nupkg` file.
4. The tool appears under the **Converters** group as **Tree View**.

## Build from source

Requirements: .NET 8 SDK or newer.

```powershell
git clone https://github.com/<your-org>/DevToysTreeViewExtension.git
cd DevToysTreeViewExtension
dotnet build -c Release
```

The `.nupkg` is produced at `nupkg/DevToysTreeViewExtension.<version>.nupkg` (output path is set by `<PackageOutputPath>` in the csproj). Install it in DevToys following the steps above.

## Project layout

```
DevToysTreeViewExtension/
├── DevToysTreeViewExtension.csproj   # net8.0, packs as DevToys plugin
├── TreeViewGuiTool.cs                # IGuiTool — split-pane UI
├── TreeViewConverter.cs              # Pure conversion logic (stack-based)
├── MyResourceAssemblyIdentifier.cs   # MEF entry point for resources
├── Strings.resx / Strings.Designer.cs # Localizable UI strings
└── README.md                         # NuGet package README
```

## How it works

1. The input text is split by line; blank lines are skipped.
2. For each line, leading whitespace count becomes the depth.
3. A stack of `(depth, node)` tracks the current ancestor chain. For each new line, the stack is popped until the top has a smaller depth — that becomes the parent. New node is pushed.
4. After parsing, each root node is rendered without a connector, and its children are recursively rendered with `├── ` / `└── ` connectors and `│   ` / `    ` continuation indent.

See [TreeViewConverter.cs](DevToysTreeViewExtension/TreeViewConverter.cs).

## License

TBD.
