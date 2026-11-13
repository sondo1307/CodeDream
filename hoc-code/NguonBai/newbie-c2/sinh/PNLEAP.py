import sys, random, json
random.seed(133)
T = []
for v in [1,4,100,400,1900,2024,2023,100000,99996,99600,99999,2100,1600]: T.append('%d\n'%v)
while len(T)<15: T.append('%d\n'%random.randint(1,100000))
print(json.dumps(T))
