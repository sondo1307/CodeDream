import sys
for line in sys.stdin:
    s = line.rstrip("\r\n")
    try:
        x = int(s)
    except ValueError:
        print("Khong phai so")
        continue
    if 1 <= x <= 10:
        print("Ban chon man " + str(x))
        break
    print("Ngoai pham vi")
