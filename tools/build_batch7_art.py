"""Procedural art for batch 7 (sleep/dark cards)."""
import math, os, sys
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba

WHITE = (235, 240, 255)
CARDS = [
    ('yawn', (120, 110, 200), 'moon'),
    ('dark_hole', (60, 40, 110), 'hole'),
    ('darkrai', (50, 30, 80), 'star'),
    ('nightmare', (80, 40, 120), 'moon'),
    ('mushroom_spore', (120, 90, 180), 'spore'),
    ('dream_eater', (100, 70, 160), 'mouth'),
    ('synchronize', (80, 120, 180), 'sync'),
    ('anxin', (200, 140, 190), 'heart'),
    ('dream_song', (110, 100, 200), 'note'),
]

def glyph(draw, kind, s, color):
    cx, cy = s/2, s/2
    if kind == 'moon':
        draw.ellipse((cx-s*.26, cy-s*.26, cx+s*.26, cy+s*.26), fill=color)
        draw.ellipse((cx-s*.10, cy-s*.30, cx+s*.42, cy+s*.20), fill=(0,0,0,0))
    elif kind == 'hole':
        for r in (0.30, 0.22, 0.14):
            draw.ellipse((cx-s*r, cy-s*r, cx+s*r, cy+s*r), outline=color, width=max(3,int(s*.03)))
    elif kind == 'star':
        pts=[]
        for i in range(10):
            r = s*.32 if i%2==0 else s*.14
            a = -math.pi/2 + i*math.pi/5
            pts.append((cx+math.cos(a)*r, cy+math.sin(a)*r))
        draw.polygon(pts, fill=color)
    elif kind == 'spore':
        draw.ellipse((cx-s*.26, cy-s*.10, cx+s*.26, cy+s*.24), fill=color)
        for dx,dy in ((-.18,-.22),(0,-.30),(.18,-.22)):
            draw.ellipse((cx+dx*s-8, cy+dy*s-8, cx+dx*s+8, cy+dy*s+8), fill=color)
    elif kind == 'mouth':
        draw.arc((cx-s*.30, cy-s*.22, cx+s*.30, cy+s*.30), 0, 180, fill=color, width=max(4,int(s*.05)))
        draw.arc((cx-s*.12, cy-s*.02, cx+s*.12, cy+s*.20), 200, 340, fill=color, width=max(3,int(s*.035)))
    elif kind == 'sync':
        draw.arc((cx-s*.30, cy-s*.30, cx+s*.30, cy+s*.30), 30, 210, fill=color, width=max(4,int(s*.045)))
        draw.arc((cx-s*.30, cy-s*.30, cx+s*.30, cy+s*.30), 210, 390, fill=color, width=max(4,int(s*.045)))
        draw.polygon([(cx+s*.26,cy-s*.26),(cx+s*.34,cy-s*.06),(cx+s*.12,cy-s*.14)], fill=color)
    elif kind == 'heart':
        draw.ellipse((cx-s*.24, cy-s*.18, cx-s*.02, cy+s*.04), fill=color)
        draw.ellipse((cx+s*.02, cy-s*.18, cx+s*.24, cy+s*.04), fill=color)
        draw.polygon([(cx-s*.24,cy-s*.06),(cx+s*.24,cy-s*.06),(cx,cy+s*.28)], fill=color)
    elif kind == 'note':
        ba.draw_note(draw, cx-s*.04, cy+s*.04, s*.46, color[:3], 240)

for i,(name,accent,kind) in enumerate(CARDS):
    im = ba._card_bg(accent, seed=500+i, center=(0.5,0.54))
    glyph(ImageDraw.Draw(im), kind, 192, WHITE + (240,))
    ba.save(ba.vignette(im, 0.42).convert('RGB'), f'images/cards/{name}.png')

for name,accent,kind in [('dark_hole',(90,60,160),'hole'),('nightmare',(100,50,150),'moon'),('mushroom_spore',(120,90,190),'spore')]:
    im = ba.orb(128, accent)
    glyph(ImageDraw.Draw(im), kind, 128, WHITE + (245,))
    ba.save(im, f'icons/powers/{name}.png')
print('batch7 art done')
