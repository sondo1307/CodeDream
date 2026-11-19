n = int(input())
nguyen_to = n >= 2
for d in range(2, n):
    if n % d == 0:
        nguyen_to = False
if nguyen_to:
    print("YES")
else:
    print("NO")
