import sys, random, json
random.seed(35)
T = []
for i in range(15): T.append('%d\n'%(i%3+1))
print(json.dumps(T))
