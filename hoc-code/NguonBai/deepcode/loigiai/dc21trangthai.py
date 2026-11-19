rules = {
    "MENU|start": "PLAYING",
    "PLAYING|pause": "PAUSED",
    "PLAYING|hit": "GAME_OVER",
    "PAUSED|resume": "PLAYING",
    "PAUSED|menu": "MENU",
    "GAME_OVER|restart": "PLAYING",
    "GAME_OVER|menu": "MENU",
}
n = int(input())
events = input().split()
state = "MENU"
lost = 0
for e in events:
    key = state + "|" + e
    if state != "EXIT" and e == "quit":
        new_state = "EXIT"
    elif key in rules:
        new_state = rules[key]
    else:
        print(f"{e}: bo qua ({state})")
        continue
    print(f"{e}: {state} -> {new_state}")
    state = new_state
    if state == "GAME_OVER":
        lost += 1
print("So luot thua:", lost)
