n = int(input())
loi = []
for i in range(n):
    ten, mong_doi, thuc_te = input().split(";")
    if mong_doi.strip() == thuc_te.strip():
        print(ten + ": DAT")
    else:
        print(ten + ": LOI")
        loi.append(ten)
if len(loi) == 0:
    print("San sang push!")
else:
    print("Can sua: " + ", ".join(loi))
