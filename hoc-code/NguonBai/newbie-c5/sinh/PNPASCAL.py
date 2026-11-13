import sys, random, json
random.seed(358)
T = []
def arr(a): return " ".join(map(str,a))
for n in [1,2,3,4,5,6,7,8,9,10,10,1,3,6,9]: T.append("%d\n"%n)
print(json.dumps(T))
