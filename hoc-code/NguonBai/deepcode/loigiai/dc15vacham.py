ax, ay, aw, ah = map(int, input().split())
bx, by, bw, bh = map(int, input().split())
overlap_x = ax < bx + bw and bx < ax + aw
overlap_y = ay < by + bh and by < ay + ah
if overlap_x and overlap_y:
    print("VA CHAM")
else:
    print("KHONG VA CHAM")
