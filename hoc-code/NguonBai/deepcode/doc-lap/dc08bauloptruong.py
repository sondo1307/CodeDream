n = int(input())
dem = {}
for _ in range(n):
    t = input().strip()
    dem[t] = dem.get(t, 0) + 1
ten = min(dem, key=lambda x: (-dem[x], x))
print(ten, dem[ten])
