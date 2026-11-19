n = int(input())
dem = 0
for d in range(1, n + 1):
    if n % d == 0:
        print(d, end=" ")
        dem += 1
print()
print(dem)
