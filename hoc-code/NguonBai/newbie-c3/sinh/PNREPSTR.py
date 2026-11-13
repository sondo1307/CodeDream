import random,sys
i=int(sys.argv[1]);r=random.Random(i)
import string
fix=[(1,'a'),(100,'codedream'),(1,'x'*50),(100,'Z'),(2,'abc123')]
if i<len(fix): n,s=fix[i]
else:
  n=r.randint(1,100); s=''.join(r.choice(string.ascii_letters+string.digits) for _ in range(r.randint(1,20)))
print(n,s)
