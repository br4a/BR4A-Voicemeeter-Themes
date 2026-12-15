# Makes resize.gif: the corner of VoiceMeeter being dragged smaller and bigger with the mouse.
# Shown in the app under "Window size". Run: python make_resize_gif.py (needs Pillow)
import math, os
from PIL import Image, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__))
W, H, S = 250, 112, 4                                   # shown at 250x112, drawn 4x bigger for smooth edges
CARD, BG, LINE, RED = (27, 27, 33), (15, 15, 19), (56, 56, 68), (232, 70, 92)
src = Image.open(os.path.join(HERE, '..', '..', 'screenshots', 'potato_inferno.png')).convert('RGB')
FULL, AX, AY = 400, -178, -92                           # window width at 100% and its fixed top-left corner (outside the picture)
ratio = src.height / src.width

mask = Image.new('L', (W * S, H * S), 0)
ImageDraw.Draw(mask).rounded_rectangle((0, 0, W * S - 1, H * S - 1), 9 * S, fill=255)

def ease(t): return t * t * (3 - 2 * t)
def corner(z): return AX + FULL * z, AY + FULL * ratio * z

def shape(pts, at, size):
    return [((at[0] + x * size) * S, (at[1] + y * size) * S) for x, y in pts]
ARROW = [(0, 0), (0, 16.5), (3.9, 12.9), (6.6, 19), (9.4, 17.8), (6.7, 11.8), (12, 11.6)]
a, b, c = 8.5, 3.0, 1.15                                # the Windows "resize" cursor, along x, then turned 45 degrees
DIAG = [(-a, 0), (-b, -5.0), (-b, -c), (b, -c), (b, -5.0), (a, 0), (b, 5.0), (b, c), (-b, c), (-b, 5.0)]
DIAG = [((x - y) * math.sqrt(.5), (x + y) * math.sqrt(.5)) for x, y in DIAG]

def cursor(im, pts, at, size):
    p = shape(pts, at, size)
    sh = Image.new('L', im.size, 0); ImageDraw.Draw(sh).polygon([(x + 1.2 * S, y + 1.8 * S) for x, y in p], fill=150)
    im.paste((0, 0, 0), (0, 0), sh.filter(ImageFilter.GaussianBlur(1.6 * S)))
    d = ImageDraw.Draw(im); d.line(p + p[:2], fill=(0, 0, 0), width=int(2.6 * S), joint='curve'); d.polygon(p, fill=(255, 255, 255))

def frame(z, at, kind, press):
    im = Image.new('RGB', (W * S, H * S), BG); d = ImageDraw.Draw(im)
    x, y = corner(z); w, h = FULL * z, FULL * ratio * z
    if press > 0:                                       # thin outline of the full size while dragging
        fx, fy = corner(1); col = tuple(int(BG[i] + (LINE[i] - BG[i]) * press) for i in range(3))
        d.rectangle((AX * S, AY * S, fx * S, fy * S), outline=col, width=S)
    win = src.resize((round(w * S), round(h * S)), Image.LANCZOS)
    glow = Image.new('L', im.size, 0); ImageDraw.Draw(glow).rectangle((AX * S, AY * S, x * S, y * S), fill=int(70 + 90 * press))
    im.paste(RED, (0, 0), glow.filter(ImageFilter.GaussianBlur(4 * S)))
    im.paste(win, (round(x * S) - win.width, round(y * S) - win.height))
    d.rectangle((AX * S, AY * S, x * S, y * S), outline=tuple(int(LINE[i] + (RED[i] - LINE[i]) * (.35 + .65 * press)) for i in range(3)), width=int(1.2 * S))
    cursor(im, ARROW if kind == 'arrow' else DIAG, at, 1.15 if kind == 'arrow' else 1.35 - .12 * press)
    out = Image.new('RGB', im.size, CARD); out.paste(im, (0, 0), mask)
    return out.resize((W, H), Image.LANCZOS)

frames = []
def add(n, fn):
    for i in range(n): frames.append(frame(*fn(ease((i + 1) / n))))
SMALL = .62; c1 = corner(1); start = (c1[0] - 74, c1[1] - 22)
add(16, lambda t: (1, (start[0] + (c1[0] - 2 - start[0]) * t, start[1] + (c1[1] - 2 - start[1]) * t), 'arrow', 0))
add(9, lambda t: (1, c1, 'diag', 0)); add(5, lambda t: (1, c1, 'diag', t))
def drag(z0, z1): return lambda t: (z0 + (z1 - z0) * t, corner(z0 + (z1 - z0) * t), 'diag', 1)
add(34, drag(1, SMALL)); add(10, drag(SMALL, SMALL)); add(34, drag(SMALL, 1)); add(5, lambda t: (1, c1, 'diag', 1 - t)); add(9, lambda t: (1, c1, 'diag', 0))
add(16, lambda t: (1, (c1[0] - 2 + (start[0] - c1[0] + 2) * t, c1[1] - 2 + (start[1] - c1[1] + 2) * t), 'arrow', 0))

# one palette for every frame: no colour flicker. The card colour is kept exact so the corners blend in.
pick = frames[::6]; sheet = Image.new('RGB', (W, H * len(pick)))
for i, f in enumerate(pick): sheet.paste(f, (0, i * H))
pal = sheet.quantize(255, method=Image.Quantize.MEDIANCUT, kmeans=3).getpalette()[:255 * 3]
pal += [0] * (255 * 3 - len(pal)) + list(CARD)
palimg = Image.new('P', (1, 1)); palimg.putpalette(pal)
out = []
for f in frames:
    q = f.quantize(palette=palimg, dither=Image.Dither.NONE); out.append(q)
out[0].save(os.path.join(HERE, 'resize.gif'), save_all=True, append_images=out[1:], duration=30, loop=0, optimize=False, disposal=1)
print(len(frames), 'frames', os.path.getsize(os.path.join(HERE, 'resize.gif')) // 1024, 'KB')
