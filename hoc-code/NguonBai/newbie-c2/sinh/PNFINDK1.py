import json,random,subprocess,os
random.seed(119)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**12
T=["1 1\n","2 1\n","2 2\n","5 3\n","5 4\n","6 3\n","6 4\n","%d %d\n"%(M,M),"%d 1\n"%M,"%d %d\n"%(M,M//2),"%d %d\n"%(M,M//2+1),"%d %d\n"%(M-1,M//2),"%d %d\n"%(M-1,M//2+1)]
for _ in range(2):
    n=R(1,M);T.append("%d %d\n"%(n,R(1,n)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNFINDK1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFINDK1.json','w'),indent=1)
print('PNFINDK1',[o.strip().replace(chr(10),'/') for _,o in out])
