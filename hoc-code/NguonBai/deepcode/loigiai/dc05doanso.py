s = int(input())
lan = 0
while True:
    g = int(input())
    if g < 1 or g > 100:
        print("Khong hop le")
        continue
    lan += 1
    if g == s:
        print("Chinh xac sau", lan, "lan!")
        break
    elif g < s:
        print("CAO HON")
    else:
        print("THAP HON")
