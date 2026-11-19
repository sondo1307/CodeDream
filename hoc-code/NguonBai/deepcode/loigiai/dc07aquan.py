a = list(map(int, input().split()))
lon_nhat = max(a)
con_lai = []
for x in a:
    if x != lon_nhat:
        con_lai.append(x)
if len(con_lai) == 0:
    print("Khong co")
else:
    print(max(con_lai))
