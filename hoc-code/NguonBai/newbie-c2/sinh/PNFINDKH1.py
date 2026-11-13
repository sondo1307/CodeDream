import json,random,subprocess,os
random.seed(127)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=999999999999999999
T=["3 1\n","3 3\n","6 4\n","6 6\n","9 7\n","12 12\n","%d %d\n"%(M,M),"%d 1\n"%M,"%d %d\n"%(M,M-1),"%d %d\n"%(M,M-3),"%d %d\n"%(M,M-5)]
for _ in range(4):
    n=3*R(1,M//3);T.append("%d %d\n"%(n,R(1,n)))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNFINDKH1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNFINDKH1.json','w'),indent=1)
print('PNFINDKH1',[o.strip().replace(chr(10),'/') for _,o in out])
