r, g, b = input().split()
r = int(r)
g = int(g)
b = int(b)
do_sang = (299 * r + 587 * g + 114 * b) // 1000
print("Do sang:", do_sang)
if do_sang >= 128:
    print("Nen sang - dung chu den")
else:
    print("Nen toi - dung chu trang")
