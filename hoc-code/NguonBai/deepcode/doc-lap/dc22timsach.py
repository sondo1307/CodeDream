n = int(input())
books = [input().rstrip('\r\n') for _ in range(n)]
kw = input().strip().lower()
found = [b for b in books if kw in b.lower()]
if found:
    print("\n".join(found))
else:
    print("Khong tim thay")
