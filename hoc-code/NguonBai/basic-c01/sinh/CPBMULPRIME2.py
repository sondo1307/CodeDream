import random, json
random.seed(15)
M = 2**64 - 1
T = ['100 3','215 4','1 3','29 3','30 3','209 4','210 4','2310 5','2309 5','6469693230 10','6469693229 10','%d 3' % M,'%d 10' % M,'%d 7' % random.randint(1, M),'%d 6' % random.randint(10**12, 10**15)]
print(json.dumps([t+'\n' for t in T]))
