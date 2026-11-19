n = int(input())
scores = list(map(int, input().split()))
top = sorted(scores, reverse=True)[:3]
for i, value in enumerate(top, start=1):
    print(f"{i}. {value}")
