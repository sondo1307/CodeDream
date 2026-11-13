import json,random,subprocess,os,sys
random.seed(205)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNNUM3'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

L=[1,9,10,1000000000000000000,999999999999999999,123456789012345678,346,12,1112,10**17+5,R(1,10**18),R(1,10**18),R(1,10**6),18,1001]
T+=["%d\n"%x for x in L]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
