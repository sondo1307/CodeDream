import json,random,subprocess,os
random.seed(115)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
R=random.randint
T=[]
M=10**6
T=["1 1 1 1\n","%d %d %d %d\n"%(M,M,M,M),"5 6 4 3\n","6 5 3 4\n","5 6 6 5\n","5 6 7 6\n","5 6 6 6\n","10 3 4 9\n","10 3 9 4\n","1 %d 1 %d\n"%(M,M),"1 %d 2 2\n"%M,"%d %d 1 1\n"%(M,M-1),"3 7 4 4\n"]
for _ in range(2):
    a,b=R(2,M),R(2,M);T.append("%d %d %d %d\n"%(a,b,R(1,min(a,b)),R(1,max(a,b))))
assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/PNRPOSEZ1.py'],input=i,capture_output=True,text=True).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/PNRPOSEZ1.json','w'),indent=1)
print('PNRPOSEZ1',[o.strip().replace(chr(10),'/') for _,o in out])
