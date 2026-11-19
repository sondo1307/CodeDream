import sys
a = [int(x) for x in sys.stdin.read().split()]
tang = giam = 0
for i in range(len(a) - 1):
    if a[i + 1] > a[i]:
        s = "tang"
        tang += 1
    elif a[i + 1] < a[i]:
        s = "giam"
        giam += 1
    else:
        s = "khong doi"
    print(f"{i + 1}->{i + 2}: {s}")
print(f"Tang: {tang}, Giam: {giam}")
