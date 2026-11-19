transitions = {
    "MENU": {"START": "PLAYING", "BOARD": "LEADERBOARD"},
    "PLAYING": {"PAUSE": "PAUSED", "DIE": "GAME_OVER"},
    "PAUSED": {"RESUME": "PLAYING", "MENU": "MENU"},
    "GAME_OVER": {"AGAIN": "PLAYING", "MENU": "MENU"},
    "LEADERBOARD": {"BACK": "MENU"},
}
state = "MENU"
n = int(input())
for i in range(n):
    e = input()
    if e in transitions[state]:
        state = transitions[state][e]
        print(state)
    else:
        print("Bo qua:", e)
