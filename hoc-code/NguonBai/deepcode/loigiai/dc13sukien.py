n = int(input())
running = True
khung = 0
so_su_kien = 0
while running and khung < n:
    dong = input().split()
    khung += 1
    for event in dong:
        if event == "NONE":
            continue
        so_su_kien += 1
        if event == "QUIT" or event == "ESC":
            running = False
print("So khung hinh da chay:", khung)
print("So su kien da xu ly:", so_su_kien)
if running:
    print("Game van dang chay")
else:
    print("Game da dong")
