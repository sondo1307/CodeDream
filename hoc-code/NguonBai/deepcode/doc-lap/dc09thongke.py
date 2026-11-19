def thong_ke(ds):
    return max(ds), min(ds), round(sum(ds) / len(ds), 2)


ds = [int(x) for x in input().split()]
lon, nho, tb = thong_ke(ds)
print("Max:", lon)
print("Min:", nho)
print("TB:", tb)
