import sys, random, json
random.seed(49)
T = []
for i in [1,2,3,4,5,6,7,8,9,10,11,12,2,12,9]: T.append('%d\n'%i)
print(json.dumps(T))
