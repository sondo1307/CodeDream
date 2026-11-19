n = int(input())
x = int(input())
lon = x
nho = x
for i in range(n - 1):
    x = int(input())
    if x > lon:
        lon = x
    if x < nho:
        nho = x
print(lon)
print(nho)
