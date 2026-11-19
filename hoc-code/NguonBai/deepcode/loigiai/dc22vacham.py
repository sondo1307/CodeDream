def check_collision(a, b):
    ax, ay, aw, ah = a
    bx, by, bw, bh = b
    return ax < bx + bw and bx < ax + aw and ay < by + bh and by < ay + ah
a = list(map(int, input().split()))
b = list(map(int, input().split()))
if check_collision(a, b):
    print("Va cham")
else:
    print("Khong va cham")
