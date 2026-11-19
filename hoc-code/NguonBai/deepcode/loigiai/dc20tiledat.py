k = int(input())
scores = [int(x) for x in input().split()]
passed = len([s for s in scores if s >= k])
print(f"Dat: {passed}/{len(scores)}")
print(f"Ti le: {passed / len(scores) * 100:.1f}%")
