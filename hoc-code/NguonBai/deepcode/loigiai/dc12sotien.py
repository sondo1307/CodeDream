s = input()
try:
    tien = int(s)
    if tien > 0:
        print("Hop le")
    else:
        print("Phai lon hon 0")
except ValueError:
    print("Khong phai so")
