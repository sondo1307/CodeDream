import json,random,subprocess,os,sys
random.seed(198)
D=os.path.dirname(os.path.abspath(__file__))+'/..'
C='PNPRIME1'
R=random.randint
def arr(a): return "%d\n%s\n"%(len(a)," ".join(map(str,a)))
T=[]

for n in [2,3,4,9,25,97,1000000000,999999937,999999929,961748941**0 if False else 999966000289,1000000007-8,2147483647%10**9,31607*31607,1000003,99991*9973]:
    pass
L=[2,3,4,9,49,97,1000000000,999999937,999999929,999950884,31607*31607,1000003,99991*9973,R(2,10**9),536870912]
T+=["%d\n"%x for x in L]

assert len(T)==15,len(T)
out=[]
for i in T:
    o=subprocess.run(['python3',D+'/loigiai/'+C+'.py'],input=i,capture_output=True,text=True,timeout=10).stdout
    out.append([i,o])
json.dump(out,open(D+'/test-sinh/'+C+'.json','w'),indent=1)
print(C,len(out),[o[:20] for _,o in out])
