a = input().split()
x = input()
while x in a:
    a.remove(x)
if len(a) == 0:
    print("Rong")
else:
    print(*a)
