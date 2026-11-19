cx, cy, r = map(int, input().split())
n = int(input())
hit = 0
for i in range(n):
    x, y = map(int, input().split())
    if (x - cx) ** 2 + (y - cy) ** 2 <= r * r:
        print("Trung")
        hit += 1
    else:
        print("Truot")
print("Tong so cu trung:", hit)
