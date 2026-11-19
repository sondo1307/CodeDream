ds = input().split()
q = int(input())
for i in range(q):
    try:
        h = int(input())
        if h < 1:
            raise IndexError
        print(ds[h - 1])
    except ValueError:
        print("Hang phai la so")
    except IndexError:
        print("Khong co hang nay")
