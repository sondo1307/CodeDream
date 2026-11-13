import sys, random, json
random.seed(42)
T = []
for i in range(15): T.append('%d\n'%(i%7+2))
print(json.dumps(T))
