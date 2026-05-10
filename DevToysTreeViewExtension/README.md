# DevToys Tree View Extension

A [DevToys](https://devtoys.app) 2.x extension that converts indented text into a box-drawing tree diagram.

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

## Installation

1. Open DevToys.
2. Go to **Settings → Manage Extensions → Install**.
3. Select the `.nupkg` file.
4. The tool appears under the **Converters** group as **Tree View**.

## Usage

1. Open the **Tree View** tool.
2. Paste or type indented text in the left pane.
3. The tree diagram appears in the right pane in real time. Copy it from the output box.
