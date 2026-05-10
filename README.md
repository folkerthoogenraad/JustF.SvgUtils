# JustF.SvgUtils

A command-line tool for packing multiple SVG files into a single SVG sprite sheet. Each input SVG is converted into a `<symbol>` element, making it easy to reference individual icons via `<use href="...">` in HTML.

## Usage

```
JustF.SvgUtils pack [OPTIONS]
```

Run the command from the directory containing your `.svg` files. All `.svg` files in the current directory will be collected and packed into a single output file.

By default, each symbol's `id` is derived from the source filename (without extension). Use `--use-svg-ids` to keep the original `id` attributes from the SVG files instead.

## Options

| Option | Description |
|---|---|
| `-o`, `--output <path>` | Output file path (default: `icons.svg`) |
| `--fill <color>` | Replace all `fill` values (except `none`) with the given color |
| `--stroke <color>` | Replace all `stroke` values (except `none`) with the given color |
| `--use-svg-ids` | Use the `id` attributes from the source SVGs instead of filenames |
| `--html-test-output <path>` | Generate an HTML test page for previewing the packed icons |
| `-v`, `--verbose` | Verbose output |

## Replacing fill and stroke colors

Use `--fill` and `--stroke` to override colors across all packed symbols. Any existing `fill` or `stroke` value (other than `none`) will be replaced. This is especially useful for making icons inherit the parent text color via `currentColor`:

```bash
# Make all icons inherit color from their parent element
JustF.SvgUtils pack --fill currentColor --stroke currentColor

# Set a specific color
JustF.SvgUtils pack --fill "#333" --stroke "#333"

# Only replace fills, leave strokes untouched
JustF.SvgUtils pack --fill currentColor
```

Elements with `fill="none"` or `stroke="none"` are left unchanged, so transparent regions and unfilled areas are preserved.

## Generating a test HTML page

Use `--html-test-output` to produce an HTML file that lets you visually inspect every icon in the sprite sheet. The page displays each icon at multiple sizes (128, 48, 32, 24, 16, 12 px) in several colors, and provides a ready-to-use code snippet.

```bash
JustF.SvgUtils pack -o icons.svg --html-test-output icons.html
```

Open `icons.html` in a browser to browse icons via a dropdown, verify rendering at different sizes, and copy the generated `<svg><use>` snippet.

## Examples

Pack all SVGs in the current directory into a sprite with `currentColor` fills and strokes, and generate a test page:

```bash
JustF.SvgUtils pack -o assets/icons.svg --fill currentColor --stroke currentColor --html-test-output assets/icons.html
```

Using the packed sprite in HTML:

```html
<svg width="24" height="24">
    <use href="assets/icons.svg#icon-name"/>
</svg>
```

Replace `icon-name` with the filename (without `.svg` extension) of the original icon, or the SVG's `id` if `--use-svg-ids` was used.
