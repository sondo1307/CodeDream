import random, json
random.seed(22)
T = ['5','10','15','1','2','3','4','6','5000000','4999999','4998753','12502500','1000000','%d' % random.randint(1, 5*10**6),'%d' % random.randint(1, 1000)]
T[11] = '4999500'
print(json.dumps([t+'\n' for t in T]))
