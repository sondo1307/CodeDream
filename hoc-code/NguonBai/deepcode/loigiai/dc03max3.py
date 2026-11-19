a = int(input())
b = int(input())
c = int(input())
lon_nhat = a
if b > lon_nhat:
    lon_nhat = b
if c > lon_nhat:
    lon_nhat = c
print(lon_nhat)
