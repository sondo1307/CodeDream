n = int(input())
ds = []
for i in range(n):
    ten, diem = input().split()
    ds.append([-int(diem), ten])
ds.sort()
for i in range(min(3, n)):
    print(f"{i + 1}. {ds[i][1]} - {-ds[i][0]}")
