r, g, b = map(int, open(0).read().split()[:3])
s = (299 * r + 587 * g + 114 * b) // 1000
print("Do sang:", s)
print("Nen sang - dung chu den" if s >= 128 else "Nen toi - dung chu trang")
