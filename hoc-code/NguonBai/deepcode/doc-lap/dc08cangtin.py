gia = {"banh mi": 15000, "xoi": 12000, "sua": 8000, "nuoc cam": 10000}
try:
    s = input()
except EOFError:
    s = ""
mon = " ".join(s.split())
if mon in gia:
    print(gia[mon])
else:
    print("Khong co mon nay")
