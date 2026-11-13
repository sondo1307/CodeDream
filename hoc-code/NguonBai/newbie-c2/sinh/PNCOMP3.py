import sys, random, json
random.seed(21)
T = []
for p in [(1,1,1,1),(100,100,100,100),(1,100,100,1),(100,1,1,100),(2,4,1,2),(3,7,6,14),(1,3,1,2),(99,100,100,99),(97,98,96,97)]: T.append('%d %d %d %d\n'%p)
while len(T)<15:
    T.append('%d %d %d %d\n'%tuple(random.randint(1,100) for _ in range(4)))
print(json.dumps(T))
