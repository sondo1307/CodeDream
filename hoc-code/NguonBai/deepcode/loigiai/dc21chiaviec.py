t, n = input().split()
t = int(t)
n = int(n)
lesson = 22
used = 0
names = []
for i in range(n):
    name, minutes = input().split()
    minutes = int(minutes)
    if used + minutes > t:
        print(f"Buoi {lesson} ({used} phut): " + ", ".join(names))
        lesson += 1
        used = 0
        names = []
    used += minutes
    names.append(name)
print(f"Buoi {lesson} ({used} phut): " + ", ".join(names))
