try:
    s = input()
except EOFError:
    s = ""
tu = s.lower().split()
dem = {}
for w in tu:
    dem[w] = dem.get(w, 0) + 1
print(len(dem))
if dem:
    best = max(dem.values())
    for w in dem:  # dict giu thu tu xuat hien dau tien
        if dem[w] == best:
            print(w, best)
            break
