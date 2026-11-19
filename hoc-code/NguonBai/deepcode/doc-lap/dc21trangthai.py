import sys
tok = sys.stdin.read().split()
n = int(tok[0])
ev = tok[1:1 + n]
LUAT = {
    ("MENU", "start"): "PLAYING",
    ("PLAYING", "pause"): "PAUSED",
    ("PLAYING", "hit"): "GAME_OVER",
    ("PAUSED", "resume"): "PLAYING",
    ("PAUSED", "menu"): "MENU",
    ("GAME_OVER", "restart"): "PLAYING",
    ("GAME_OVER", "menu"): "MENU",
}
st = "MENU"
k = 0
out = []
for e in ev:
    moi = None
    if st != "EXIT":
        if e == "quit":
            moi = "EXIT"
        else:
            moi = LUAT.get((st, e))
    if moi is None:
        out.append(f"{e}: bo qua ({st})")
    else:
        out.append(f"{e}: {st} -> {moi}")
        st = moi
        if moi == "GAME_OVER":
            k += 1
out.append(f"So luot thua: {k}")
print("\n".join(out))
