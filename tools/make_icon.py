#!/usr/bin/env python3
"""Draws the original VPet Golden Boost icon / Steam Workshop preview (512x512 PNG).

Usage: python3 tools/make_icon.py [output.png]
Requires Pillow. The in-game Workshop uploader rejects icon.png files larger than 500 KB.
"""
import math
import random
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont

SIZE = 512
SCALE = 2  # supersample, then downscale for smooth edges
S = SIZE * SCALE

FONT_CANDIDATES = [
    "/usr/share/fonts/noto/NotoSans-Black.ttf",
    "/usr/share/fonts/noto/NotoSans-Bold.ttf",
    "/usr/share/fonts/TTF/DejaVuSans-Bold.ttf",
    "/usr/share/fonts/liberation/LiberationSans-Bold.ttf",
]


def font(size):
    for path in FONT_CANDIDATES:
        if Path(path).exists():
            return ImageFont.truetype(path, size)
    return ImageFont.load_default(size)


def radial_background():
    img = Image.new("RGB", (S, S))
    px = img.load()
    cx, cy = S * 0.5, S * 0.42
    max_d = math.hypot(S, S) * 0.6
    for y in range(S):
        for x in range(S):
            t = min(1.0, math.hypot(x - cx, y - cy) / max_d)
            r = int(52 * (1 - t) + 14 * t)
            g = int(34 * (1 - t) + 10 * t)
            b = int(96 * (1 - t) + 34 * t)
            px[x, y] = (r, g, b)
    return img.convert("RGBA")


def rays(draw, cx, cy):
    for i in range(24):
        a0 = i * (2 * math.pi / 24)
        a1 = a0 + math.pi / 48
        r = S
        draw.polygon(
            [(cx, cy), (cx + r * math.cos(a0), cy + r * math.sin(a0)), (cx + r * math.cos(a1), cy + r * math.sin(a1))],
            fill=(255, 214, 90, 26),
        )


def coin(layer, cx, cy, radius):
    draw = ImageDraw.Draw(layer)
    draw.ellipse([cx - radius, cy - radius + 26 * SCALE, cx + radius, cy + radius + 26 * SCALE], fill=(140, 82, 8, 255))
    for i in range(radius, 0, -2):
        t = i / radius
        color = (int(255 - 40 * t), int(222 - 70 * t), int(92 - 70 * t), 255)
        draw.ellipse([cx - i, cy - i, cx + i, cy + i], fill=color)
    rim = int(radius * 0.84)
    draw.ellipse([cx - rim, cy - rim, cx + rim, cy + rim], outline=(176, 104, 10, 255), width=7 * SCALE)
    shine = Image.new("RGBA", layer.size, (0, 0, 0, 0))
    ImageDraw.Draw(shine).ellipse(
        [cx - radius * 0.62, cy - radius * 0.78, cx + radius * 0.1, cy - radius * 0.38],
        fill=(255, 250, 220, 110),
    )
    layer.alpha_composite(shine.filter(ImageFilter.GaussianBlur(10 * SCALE)))


def arrow(draw, cx, top, width, height, fill, outline):
    shaft = width * 0.38
    head = height * 0.48
    pts = [
        (cx, top),
        (cx + width / 2, top + head),
        (cx + shaft / 2, top + head),
        (cx + shaft / 2, top + height),
        (cx - shaft / 2, top + height),
        (cx - shaft / 2, top + head),
        (cx - width / 2, top + head),
    ]
    draw.polygon(pts, fill=fill, outline=outline, width=5 * SCALE)


def sparkle(draw, x, y, r, alpha):
    c = (255, 246, 200, alpha)
    draw.polygon([(x, y - r), (x + r * 0.22, y - r * 0.22), (x + r, y), (x + r * 0.22, y + r * 0.22),
                  (x, y + r), (x - r * 0.22, y + r * 0.22), (x - r, y), (x - r * 0.22, y - r * 0.22)], fill=c)


def outlined_text(draw, xy, text, fnt, fill, stroke, stroke_width):
    draw.text(xy, text, font=fnt, fill=fill, anchor="mm", stroke_width=stroke_width, stroke_fill=stroke)


def main(out_path):
    random.seed(7)
    img = radial_background()

    glow = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    rays(ImageDraw.Draw(glow), S * 0.5, S * 0.42)
    ImageDraw.Draw(glow).ellipse([S * 0.18, S * 0.1, S * 0.82, S * 0.74], fill=(255, 190, 60, 70))
    img = Image.alpha_composite(img, glow.filter(ImageFilter.GaussianBlur(18 * SCALE)))

    layer = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    coin(layer, int(S * 0.5), int(S * 0.42), int(S * 0.27))
    draw = ImageDraw.Draw(layer)
    outlined_text(draw, (S * 0.5, S * 0.40), "XP", font(int(150 * SCALE)), (255, 252, 236, 255), (150, 86, 6, 255), 6 * SCALE)
    arrow(draw, S * 0.79, S * 0.13, 96 * SCALE, 150 * SCALE, (110, 230, 120, 255), (20, 90, 40, 255))
    img = Image.alpha_composite(img, layer)

    sparkles = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    sd = ImageDraw.Draw(sparkles)
    for _ in range(16):
        x, y = random.uniform(0.06, 0.94) * S, random.uniform(0.05, 0.72) * S
        if math.hypot(x - S * 0.5, y - S * 0.42) < S * 0.3:
            continue
        sparkle(sd, x, y, random.uniform(8, 20) * SCALE, random.randint(150, 240))
    img = Image.alpha_composite(img, sparkles)

    text = ImageDraw.Draw(img)
    outlined_text(text, (S * 0.5, S * 0.82), "GOLDEN BOOST", font(int(56 * SCALE)), (255, 214, 72, 255), (60, 30, 4, 255), 5 * SCALE)
    outlined_text(text, (S * 0.5, S * 0.92), "XP  +  MONEY", font(int(30 * SCALE)), (236, 230, 255, 255), (30, 20, 60, 255), 3 * SCALE)

    final = img.resize((SIZE, SIZE), Image.LANCZOS).convert("RGB")
    out = Path(out_path)
    out.parent.mkdir(parents=True, exist_ok=True)
    final.save(out, "PNG", optimize=True)
    size = out.stat().st_size
    print(f"wrote {out} ({size} bytes)")
    if size > 500 * 1024:
        sys.exit("icon.png exceeds the 500 KB Workshop limit")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "mod/icon.png")
