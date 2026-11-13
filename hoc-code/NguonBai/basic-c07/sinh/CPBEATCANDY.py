import random,json
random.seed(181);T=[]
for n in [1,2,3,9,10,11,100,999,10**18,10**18-1,123456789]+[random.randint(1,10**random.randint(3,18)) for _ in range(4)]:
    T.append('%d\n'%n)
print(json.dumps(T))
