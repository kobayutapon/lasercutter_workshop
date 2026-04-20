import os
import copy
import subprocess
from lxml import etree

# --- 設定 ---
INPUT_FILE = "LaserCutterWorkshop-2025.svg"
BASE_OUTPUT_DIR = "output_layers"

INKSCAPE_PATH = r".\inkscape-1.2.2\bin\inkscape.exe"

# カット用（EMF/SVG）
FIXED_STROKE_WIDTH = "0.001mm"
STROKE_COLOR = "#000000"

# PNGプレビュー用
PNG_STROKE_WIDTH = "0.2mm"

# ----------------


def parse_style(style_text: str) -> dict:
    result = {}
    if not style_text:
        return result
    for item in style_text.split(";"):
        if ":" in item:
            k, v = item.split(":", 1)
            result[k.strip()] = v.strip()
    return result


def build_style(style_dict: dict) -> str:
    return ";".join(f"{k}:{v}" for k, v in style_dict.items())


def get_effective_attr(elem, name: str):
    style_dict = parse_style(elem.get("style", ""))
    if name in style_dict:
        return style_dict[name]
    return elem.get(name)


def is_visible_stroke(elem) -> bool:
    stroke = get_effective_attr(elem, "stroke")
    if stroke is None:
        return False
    stroke = stroke.strip().lower()
    if stroke in ("none", ""):
        return False
    return True


def has_visible_fill(elem) -> bool:
    fill = get_effective_attr(elem, "fill")
    if fill is None:
        return True  # デフォルトは塗りあり
    fill = fill.strip().lower()
    if fill in ("none", ""):
        return False
    return True


def should_fix_for_cut(elem) -> bool:
    return is_visible_stroke(elem) and not has_visible_fill(elem)


def apply_cut_style(elem):
    style_dict = parse_style(elem.get("style", ""))

    style_dict["stroke"] = STROKE_COLOR
    style_dict["stroke-width"] = FIXED_STROKE_WIDTH
    style_dict["fill"] = "none"

    elem.set("style", build_style(style_dict))

    for attr in ("stroke", "stroke-width", "fill"):
        if attr in elem.attrib:
            del elem.attrib[attr]


def apply_png_style(elem):
    style_dict = parse_style(elem.get("style", ""))

    if "stroke" in style_dict and style_dict.get("fill", "none") == "none":
        style_dict["stroke-width"] = PNG_STROKE_WIDTH
        elem.set("style", build_style(style_dict))
    else:
        if elem.get("stroke") not in (None, "none") and elem.get("fill") in (None, "none"):
            elem.set("stroke-width", PNG_STROKE_WIDTH)


def export_layers_with_stroke_fix():
    os.makedirs(BASE_OUTPUT_DIR, exist_ok=True)

    parser = etree.XMLParser(remove_blank_text=True)
    original_tree = etree.parse(INPUT_FILE, parser)

    ns = {
        "svg": "http://www.w3.org/2000/svg",
        "inkscape": "http://www.inkscape.org/namespaces/inkscape"
    }

    original_root = original_tree.getroot()
    original_layers = original_root.xpath("//svg:g[@inkscape:groupmode='layer']", namespaces=ns)

    for layer_index, original_layer in enumerate(original_layers):
        tree = copy.deepcopy(original_tree)
        root = tree.getroot()
        layers = root.xpath("//svg:g[@inkscape:groupmode='layer']", namespaces=ns)
        layer = layers[layer_index]

        layer_label = layer.get("{http://www.inkscape.org/namespaces/inkscape}label", f"layer_{layer_index}")
        safe_dir_name = "".join(c for c in layer_label if c.isalnum() or c in (" ", "_", "-")).strip()
        if not safe_dir_name:
            safe_dir_name = f"layer_{layer_index}"

        layer_dir = os.path.join(BASE_OUTPUT_DIR, safe_dir_name)
        os.makedirs(layer_dir, exist_ok=True)

        print(f"処理中: {safe_dir_name}")

        # 表示制御
        for l in layers:
            l.set("style", "display:none")
        layer.set("style", "display:inline")

        elements = layer.xpath(".//*[not(self::svg:g)]", namespaces=ns)

        # --- カット用処理 ---
        for elem in elements:
            if should_fix_for_cut(elem):
                # apply_cut_style(elem)
                pass

        temp_svg = os.path.join(layer_dir, "cut.svg")
        tree.write(temp_svg, encoding="utf-8", xml_declaration=True)

        # --- PNG用（別ツリー） ---
        png_tree = copy.deepcopy(tree)
        png_root = png_tree.getroot()

        png_elements = png_root.xpath(".//*[not(self::svg:g)]", namespaces=ns)

        for elem in png_elements:
            apply_png_style(elem)

        temp_svg_png = os.path.join(layer_dir, "preview.svg")
        png_tree.write(temp_svg_png, encoding="utf-8", xml_declaration=True)

        # --- 出力 ---
        base_cmd = [
            INKSCAPE_PATH,
            "--export-background=#ffffff",
            "--export-background-opacity=1.0"
        ]

        # PNG（太線）
        subprocess.run(
            base_cmd + [temp_svg_png, "--export-type=png", "--export-filename", os.path.join(layer_dir, "cut.png")],
            check=True, capture_output=True
        )

        # EMF（細線）
        subprocess.run(
            base_cmd + [temp_svg, "--export-type=emf", "--export-filename", os.path.join(layer_dir, "cut.emf")],
            check=True, capture_output=True
        )

    print("完了しました")


if __name__ == "__main__":
    export_layers_with_stroke_fix()