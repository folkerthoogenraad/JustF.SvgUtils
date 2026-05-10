# JustF.SvgUtils

A command line tool for working with SVG's in different contexts. It can provide packing, color swapping, stroke adjusting, etc.

## Usage

First, you need to build this project. Then you can use the executable to do your SVG utils. It is recommended to create a
bash or powershell or whatever file to call this and add it to your path.

```
svg-utils <command> [options]
```

## Commands

### `svg-utils pack [options]`
Run the command from the directory containing your `.svg` files. All `.svg` files in the current directory will be 
collected and packed into a single symbols output file. This file can then be used in a website to get icons, for example.

| Option | Description                                                                                                         |
|---|---------------------------------------------------------------------------------------------------------------------|
| `-o`, `--output <path>` | Output file path (default: `pack.svg`)                                                                              |
| `--fill <color>` | Replace all `fill` values (except `none`) with the given color                                                      |
| `--stroke <color>` | Replace all `stroke` values (except `none`) with the given color                                                    |
| `--use-svg-ids` | Use the `id` attributes from the source SVGs instead of filenames. Default behaviour is to use the file name as id. |
| `--html-test-output <path>` | Generate an HTML test page for previewing the packed icons                        |
| `-v`, `--verbose` | Verbose output                                                                                                      |

```bash
svg-utils pack --fill currentColor --stroke currentColor -o icons.svg
```

The SVG can then be used in your html page by referencing the icon.

```html
<svg width="24" height="24">
    <use href="assets/icons.svg#icon-name"/>
</svg>
```


## Examples uses

```bash
# Make all icons inherit color from their parent element
svg-utils pack --fill currentColor --stroke currentColor

# Set a specific color
svg-utils pack --fill "#333" --stroke "#333"

# Only replace fills, leave strokes untouched
svg-utils pack --fill currentColor
```
