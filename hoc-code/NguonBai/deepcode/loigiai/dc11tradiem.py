n = int(input())
diem = {}
for i in range(n):
    ten, d = input().split()
    diem[ten] = int(d)
q = int(input())
for i in range(q):
    ten = input()
    try:
        print(ten + ":", diem[ten])
    except KeyError:
        print(ten + ": khong tim thay")
