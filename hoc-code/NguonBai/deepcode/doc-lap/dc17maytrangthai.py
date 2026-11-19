import sys
d = sys.stdin.read().split()
n = int(d[0])
luat = {
    "MENU": {"START": "PLAYING", "BOARD": "LEADERBOARD"},
    "PLAYING": {"PAUSE": "PAUSED", "DIE": "GAME_OVER"},
    "PAUSED": {"RESUME": "PLAYING", "MENU": "MENU"},
    "GAME_OVER": {"AGAIN": "PLAYING", "MENU": "MENU"},
    "LEADERBOARD": {"BACK": "MENU"},
}
tt = "MENU"
out = []
for e in d[1:1 + n]:
    if e in luat[tt]:
        tt = luat[tt][e]
        out.append(tt)
    else:
        out.append("Bo qua: " + e)
print("\n".join(out))
