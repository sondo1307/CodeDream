n = int(input())
a = [int(t) for t in input().split()]
b = [int(t) for t in input().split()]
best = 0
for i in range(n):
    if abs(a[i] - b[i]) > abs(a[best] - b[best]):
        best = i
print(f"Thang {best + 1}: {abs(a[best] - b[best])}")
