while True:
    try:
        x = int(input())
    except ValueError:
        print("Khong phai so")
        continue
    if 1 <= x <= 10:
        print("Ban chon man", x)
        break
    print("Ngoai pham vi")
