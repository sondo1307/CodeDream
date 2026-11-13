import sys, random, json
random.seed(140)
T = []
for t in [(2,400),(2,800),(2,100),(2,1000),(2,4),(2,1),(2,996),(2,999),(1,1),(12,1000),(4,500),(6,7),(9,123),(11,999),(7,600)]: T.append('%d %d\n'%t)
print(json.dumps(T))
