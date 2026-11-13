import sys, random, json
random.seed(350)
T = []
def arr(a): return " ".join(map(str,a))
for n in [1,2,3,4,5,7,10,13,20,31,50,64,100,150,200]: T.append("%d\n"%n)
print(json.dumps(T))
