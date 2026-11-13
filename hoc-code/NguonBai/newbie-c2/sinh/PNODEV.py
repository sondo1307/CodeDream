import sys, random, json
random.seed(56)
T = []
for v in [0,1,-1,2,-2,100000,-100000,99999,-99999,-7,-8]: T.append('%d\n'%v)
while len(T)<15: T.append('%d\n'%random.randint(-100000,100000))
print(json.dumps(T))
