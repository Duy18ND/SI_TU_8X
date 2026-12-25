"""Draws the papers of the endings, in the hand of the T28 textures, with the project's own OFL fonts.
Usage: python Tools/gen_papers.py          (needs Pillow, numpy)
       python Tools/gen_papers.py --patch  (one-off: takes the "Tiến is Tí" spoiler out of two Act 1-2 papers)
       python Tools/gen_papers.py --patch-phones  (one-off: unreachable phone numbers, Nghĩa Tân on the Lò flyer)
"""
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

OLD = "Assets/Art/Textures2004/"
NEW = "Assets/Resources/Papers/"
HAND = "Assets/Fonts/PatrickHand-Regular.ttf"
BOLD = "Assets/Fonts/BeVietnamPro-Bold.ttf"
SEMI = "Assets/Fonts/BeVietnamPro-SemiBold.ttf"
INK, RED, GREY = (30, 44, 92), (176, 34, 30), (112, 106, 100)
rng = np.random.default_rng(199)


def font(path, size):
    return ImageFont.truetype(path, size)


def erase(im, box, source_x, period=1):
    """Covers box with blank paper taken from the same rows, so ruled lines stay continuous."""
    x0, y0, x1, y1 = box
    width = im.width - 24 - source_x
    width -= width % period
    tile = im.crop((source_x, y0, source_x + width, y1))
    x = x0
    while x < x1:
        im.paste(tile.crop((0, 0, min(width, x1 - x), y1 - y0)), (x, y0))
        x += width


def text(im, xy, s, size, color, path=HAND, anchor="ls"):
    ImageDraw.Draw(im).text(xy, s, font=font(path, size), fill=color, anchor=anchor)


def strike(im, x0, x1, y):
    d = ImageDraw.Draw(im)
    d.line([(x0, y), ((x0 + x1) // 2, y - 3), (x1, y + 2)], fill=RED, width=3)


def paper(w, h, base):
    grain = np.asarray(Image.fromarray(rng.integers(0, 255, (h // 2, w // 2), dtype=np.uint8)).resize((w, h)), dtype=float)
    px = np.array(base, dtype=float)[None, None, :] + ((grain - 128) / 128 * 7)[..., None]
    return Image.fromarray(px.clip(0, 255).astype(np.uint8))


def scrawl(im, x, y, s, size, color):
    """Uneven hand: every letter drifts and leans a little."""
    f = font(HAND, size)
    for i, ch in enumerate(s):
        advance = f.getlength(ch)
        glyph = Image.new("L", (int(advance) + size, size * 2), 0)
        ImageDraw.Draw(glyph).text((size // 2, int(size * 1.4)), ch, font=f, fill=235, anchor="ls", stroke_width=1)
        glyph = glyph.rotate(float(rng.uniform(-9, 7)), resample=Image.BICUBIC, center=(size // 2, int(size * 1.4)))
        im.paste(color, (int(x) - size // 2, int(y + rng.uniform(-6, 6)) - int(size * 1.4)), glyph)
        x += advance * rng.uniform(0.98, 1.12)


def father_note():
    w, h = 1100, 720
    im = paper(w, h, (240, 230, 206))
    shade = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(shade)
    d.line([(w // 2 + 4, 0), (w // 2 - 3, h)], fill=90, width=7)
    d.line([(0, h // 2 - 3), (w, h // 2 + 4)], fill=90, width=7)
    im.paste((150, 132, 100), (0, 0), shade.filter(ImageFilter.GaussianBlur(3)))
    scrawl(im, 130, 270, "Cắm gì thì cắm.", 104, INK)
    scrawl(im, 105, 510, "Đừng cắm cái tên mình.", 98, INK)
    return im


def certificate():
    w, h = 1500, 1000
    im = paper(w, h, (250, 240, 208))
    d = ImageDraw.Draw(im)
    d.rectangle((36, 36, w - 37, h - 37), outline=RED, width=14)
    d.rectangle((64, 64, w - 65, h - 65), outline=(206, 158, 52), width=5)
    for cx, cy in ((64, 64), (w - 65, 64), (64, h - 65), (w - 65, h - 65)):
        d.ellipse((cx - 26, cy - 26, cx + 26, cy + 26), fill=(206, 158, 52), outline=RED, width=5)
    m = w // 2
    text(im, (m, 150), "NGÕ 199 · XÓM TRỌ BÀ SÁU", 40, INK, SEMI, "ms")
    text(im, (m, 345), "BẰNG KHEN", 140, RED, BOLD, "ms")
    text(im, (m, 445), "Tặng sĩ tử phòng 404", 48, INK, SEMI, "ms")
    text(im, (m, 550), "TÙNG", 92, INK, HAND, "ms")
    d.line((m - 260, 572, m + 260, 572), fill=GREY, width=3)
    text(im, (m, 675), "Đã được America Đình", 66, RED, BOLD, "ms")
    text(im, (m, 760), "dạy dỗ thành công!", 66, RED, BOLD, "ms")
    text(im, (330, 885), "Hè 2004", 46, INK, HAND, "ms")
    text(im, (w - 350, 885), "Chữ ký: Mì 2 Tôm", 46, INK, HAND, "ms")
    return im


def ledger(struck, tung):
    im = Image.open(OLD + "tex_baba_ledger.png").convert("RGB")
    if struck:
        strike(im, 118, 412, 283)
        strike(im, 150, 676, 337)
        strike(im, 150, 626, 391)
        strike(im, 150, 616, 445)
    if tung:
        text(im, (125, 940), "7. Tùng – đỗ thì về trả.", 42, INK)
    return im


def patch_spoilers():
    im = Image.open(OLD + "tex_baba_ledger.png").convert("RGB")
    erase(im, (318, 258, 604, 302), 640)
    text(im, (326, 292), " 404):", 33, RED)
    erase(im, (122, 530, 684, 582), 690)
    text(im, (125, 563), "5. Anh Cả (gần Cô Tư) — 5 trà đá  5.000đ", 31, INK)
    im.save(OLD + "tex_baba_ledger.png")

    im = Image.open(OLD + "tex_breaker_note.png").convert("RGB")
    im.paste(im.crop((155, 528, 465, 570)), (515, 528))  # 360 px left: same phase of the 30 px grid
    text(im, (522, 562), "— Tiến 404 (đã dính 2 lần)", 28, (92, 66, 44))
    im.save(OLD + "tex_breaker_note.png")


def cover_from_band(im, box, band):
    """Covers box with the blank band y0..y1 of the same columns, mirrored back and forth, so folds stay straight."""
    x0, y0, x1, y1 = box
    strip = im.crop((x0, band[0], x1, band[1]))
    y, flip = y0, False
    while y < y1:
        piece = strip.transpose(Image.FLIP_TOP_BOTTOM) if flip else strip
        im.paste(piece.crop((0, 0, x1 - x0, min(strip.height, y1 - y))), (x0, y))
        y, flip = y + strip.height, not flip


def fit(path, s, width):
    size = 10
    while font(path, size + 1).getlength(s) <= width:
        size += 1
    return size


def patch_phones():
    """Phone numbers nobody can own: no Vietnamese number starts with 00, no subscriber number starts with 0."""
    black, red = (22, 22, 26), (178, 34, 34)
    im = Image.open(OLD + "tex_flyer_khoancat.png").convert("RGB")
    cover_from_band(im, (32, 238, 738, 314), (206, 236))
    text(im, (384, 302), "ĐT: 0000.199.199", fit(BOLD, "ĐT: 0000.199.199", 670), black, BOLD, "ms")
    cover_from_band(im, (60, 338, 720, 384), (206, 236))
    line = "04.000.2004  (GỌI LÀ CÓ MẶT)"
    text(im, (384, 375), line, fit(BOLD, line, 610), red, BOLD, "ms")
    im.save(OLD + "tex_flyer_khoancat.png")

    im = Image.open(OLD + "tex_address_note.png").convert("RGB")
    im.paste(im.crop((800, 484, 960, 536)), (640, 484))
    im.paste(im.crop((800, 484, 864, 536)), (576, 484))
    text(im, (580, 523), "0350.000.199", 40, (26, 40, 92))
    im.save(OLD + "tex_address_note.png")

    im = Image.open(OLD + "tex_flyer_lo99.png").convert("RGB")
    cover_from_band(im, (90, 820, 680, 866), (803, 819))
    line = "ĐỊA CHỈ: ĐẦU NGÕ 199 — NGHĨA TÂN"
    text(im, (385, 856), line, fit(BOLD, line, 565), (248, 214, 92), BOLD, "ms")
    im.save(OLD + "tex_flyer_lo99.png")


def main():
    if "--patch-phones" in sys.argv:
        patch_phones()
        return
    if "--patch" in sys.argv:
        patch_spoilers()
        return
    os.makedirs(NEW, exist_ok=True)
    for name, im in (("tex_father_note", father_note()), ("tex_certificate", certificate()),
                     ("tex_ledger_struck", ledger(True, False)), ("tex_ledger_tung", ledger(False, True)),
                     ("tex_ledger_tung_struck", ledger(True, True))):
        im.save(NEW + name + ".png")


if __name__ == "__main__":
    main()
