mau = input().split()
k = int(input())
t = int(input())
print(mau[(t // k) % len(mau)])
