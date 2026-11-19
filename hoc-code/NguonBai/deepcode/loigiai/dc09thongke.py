def thong_ke(ds):
    return max(ds), min(ds), round(sum(ds) / len(ds), 2)
ds = []
for x in input().split():
    ds.append(int(x))
lon, nho, tb = thong_ke(ds)
print("Max:", lon)
print("Min:", nho)
print("TB:", tb)
