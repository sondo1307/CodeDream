# Sinh test cho mppassword
import json, random
random.seed(1)

P = [('blue','bluegreen'),('blue','blue'),('green','bluegreen'),('Blue','bluegreen'),('blue','Bluegreen'),('blue','bluegreen1'),('blue','green'),('bluegreen','blue'),('blu','bluegreen'),('BLUE','BLUEGREEN'),('blue1','bluegreen'),('red','red'),('blue','bluegree'),('a','b'),('blue','123456')]
print(json.dumps(['%s\n%s\n' % p for p in P]))
