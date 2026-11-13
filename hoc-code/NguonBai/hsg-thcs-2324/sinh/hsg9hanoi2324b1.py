import random,json
random.seed(311);T=[]
for a,b in [(1,1),(3,2),(2,1000),(1000,1),(1000,1000),(3,1000),(1000,2),(999,666),(10,10)]: T.append(f"{a}\n{b}\n")
while len(T)<15: T.append(f"{random.randint(1,1000)}\n{random.randint(1,1000)}\n")
print(json.dumps(T))
