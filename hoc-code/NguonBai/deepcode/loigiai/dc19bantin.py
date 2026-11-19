n = int(input())
name1 = input()
t1 = [int(t) for t in input().split()]
name2 = input()
t2 = [int(t) for t in input().split()]
avg1 = sum(t1) / n
avg2 = sum(t2) / n
print(f"{name1}: max={max(t1)}, min={min(t1)}, tb={avg1:.1f}")
print(f"{name2}: max={max(t2)}, min={min(t2)}, tb={avg2:.1f}")
if sum(t1) > sum(t2):
    print("Nong hon trung binh:", name1)
elif sum(t1) < sum(t2):
    print("Nong hon trung binh:", name2)
else:
    print("Nong hon trung binh: bang nhau")
count = 0
for i in range(n):
    if t1[i] > t2[i]:
        count += 1
print(f"So thang {name1} nong hon {name2}: {count}")
