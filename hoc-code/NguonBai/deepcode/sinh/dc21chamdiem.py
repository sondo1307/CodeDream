import json, random
random.seed(2102)
ca = [[1,1,1,1,1],[5,5,5,5,5],[4,4,4,4,4],[4,4,4,4,3],[3,3,3,3,3],[3,3,3,3,2],
      [1,5,5,4,5],[5,1,3,3,3],[2,2,2,2,2],[5,5,5,1,3],[1,2,3,4,5],[5,5,5,5,1]]
while len(ca) < 18:
    c = [random.randint(1, 5) for _ in range(5)]
    if c not in ca and c != [5,4,5,5,4]:
        ca.append(c)
print(json.dumps([" ".join(map(str, c)) + "\n" for c in ca]))
