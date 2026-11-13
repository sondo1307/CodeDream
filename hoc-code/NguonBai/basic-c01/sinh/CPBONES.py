import random,json
random.seed(29)
T=[str(x)+'\n' for x in [1,2,3,9,10,11,12,19,20,100,1000,99999,100000,54321,random.randint(100,10000)]]
print(json.dumps(T))
