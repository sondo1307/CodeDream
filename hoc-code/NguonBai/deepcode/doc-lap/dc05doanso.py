def doc():
    while True:
        line = input().strip()
        if line:
            return int(line)

s = doc()
k = 0
while True:
    try:
        g = doc()
    except EOFError:
        break
    if g < 1 or g > 100:
        print("Khong hop le")
        continue
    k += 1
    if g < s:
        print("CAO HON")
    elif g > s:
        print("THAP HON")
    else:
        print("Chinh xac sau " + str(k) + " lan!")
        break
