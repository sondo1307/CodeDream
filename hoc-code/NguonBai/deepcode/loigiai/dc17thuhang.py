n = int(input())
scores = list(map(int, input().split()))
s = int(input())
rank = 1
for value in scores:
    if value > s:
        rank += 1
print("Hang:", rank)
if rank <= 5:
    print("Vao TOP 5!")
else:
    print("Chua vao TOP 5")
