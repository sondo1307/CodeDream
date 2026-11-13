import json,random,subprocess,os,sys
random.seed(211)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNDTABLE1'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

L=[(1,1,'a'),(1,100,'#'),(100,1,'*'),(100,100,'z'),(3,4,'a'),(2,5,'X'),(5,2,'1'),(R(1,100),R(1,100),'@'),(R(1,100),R(1,100),'$'),(R(1,100),R(1,100),'b'),(10,10,'+'),(7,3,'?'),(R(1,20),R(1,20),'9'),(50,99,'-'),(99,50,'=')]
T+=["%d %d %s\n"%x for x in L]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
